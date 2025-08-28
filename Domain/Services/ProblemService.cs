using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Extension;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Extensions;
using CleanBase.Core.Filter;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.Services.Storage;
using Core.Clients;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.Helpers;
using Core.Services;
using Core.Storage;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Submission;
using Domain.Commons;
using Domain.Extensions.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;
using System.Text;

namespace Domain.Services
{
    public partial class ProblemService : ServiceBase<Problem, ProblemRequest, ProblemResponse, GetAllProblemRequest>, IProblemService
    {
        private readonly HttpClient _gradeSQLClient;
        private IProblemCategoryService _problemCategoryService;
        private readonly IFilterFactory _filterFactory;
        private readonly IExternalStorageService _storageService;
        private readonly string _problemsContainerName;
        private readonly IRepository<Submission> _submissionRepository;
        private readonly IRepository<SubmissionHistory> _submissionHistoryRepository;
        private readonly IRepository<ProblemInClassroom> _problemInClassroomRepository;
        private readonly IRepository<ProblemInContest> _problemInContestRepository;
        private readonly IRepository<ProblemCategory> _problemCategoryRepository;
        private readonly IRepository<TeamInvolvement> _teamInvolvementRepository;
        private readonly IRepository<Topic> _topicRepository;
        private readonly UserRole _currentUserRole;

        public ProblemService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            IProblemCategoryService problemCategoryService,
            IOptions<StorageConfig> storageConfigOptions,
            IStorageService<IExternalStorageService> storageServiceInterface,
            IFilterFactory filterFactory,
            ICampscholarClientFactory campscholarClientFactory,
            IHttpContextAccessor httpContextAccessor) : base(coreProvider, unitOfWork)
        {
            _gradeSQLClient = campscholarClientFactory.CreateHttpClient(InternalClient.GradeSQLSubmission);
            _problemCategoryService = problemCategoryService;
            _storageService = storageServiceInterface.Service;
            _problemsContainerName = storageConfigOptions.Value.Container.Problems;
            _filterFactory = filterFactory;
            _submissionRepository = UnitOfWork.GetRepositoryByEntityType<Submission>();
            _submissionHistoryRepository = UnitOfWork.GetRepositoryByEntityType<SubmissionHistory>();
            _problemInClassroomRepository = UnitOfWork.GetRepositoryByEntityType<ProblemInClassroom>();
            _problemInContestRepository = UnitOfWork.GetRepositoryByEntityType<ProblemInContest>();
            _problemCategoryRepository = UnitOfWork.GetRepositoryByEntityType<ProblemCategory>();
            _teamInvolvementRepository = UnitOfWork.GetRepositoryByEntityType<TeamInvolvement>();
            _topicRepository = UnitOfWork.GetRepositoryByEntityType<Topic>();

            var user = httpContextAccessor.HttpContext.User;
            if (user is not null)
            {
                _currentUserRole = UserHelper.GetUserRole(user);
            }
        }

        public async Task<ProblemResponse> GetProblemByIdAsync(Guid id)
        {
            var userId = IdentityProvider.Identity?.UserId;
            var problem = (await Repository.Where(p => p.Id == id)
                            .Include(p => (p as ProblemInClassroom)!.Parent!)
                                .ThenInclude(p => p.ProblemCategories!)
                                    .ThenInclude(pc => pc.Category)
                            .Include(p => (p as ProblemInContest)!.Parent!)
                                .ThenInclude(p => p.ProblemCategories!)
                                    .ThenInclude(pc => pc.Category)
                            .Include(p => p.ProblemCategories!)
                                .ThenInclude(pc => pc.Category)
                            .FirstOrDefaultAsync()) ?? throw new DomainException("Problem not found.", ErrorCode.NotFound);
            var response = Mapper.Map<ProblemResponse>(problem);

            if (userId == null || userId == Guid.Empty || _currentUserRole != UserRole.Student)
            {
                return response;
            }

            var submission = await _submissionRepository
                .Where(s => s.ProblemId == id && s.UserId == userId && !(s.Problem is ProblemInContest))
                .Include(s => s.Grading)
                .OrderByDescending(s => s.UpdatedDate)
                .FirstOrDefaultAsync();

            response.ResolvedStatus = GetResolvedStatus(submission);

            return response;
        }

        public async Task<Guid> CreateOrUpdateProblemAsync(ProblemRequest request)
        {
            Problem problem;

            var problemId = request.Id is null ? Guid.NewGuid() : request.Id;
            var problemFileName = PathHelper.ParseToMdFileName(problemId.ToString()!);

            if (request.Id == null)
            {
                problem = Mapper.Map<Problem>(request);
                problem.Id = problemId.Value;
                problem.ProblemFileName = problemFileName;
                await Repository.AddAsync(problem);
            }
            else
            {
                problem = await Repository.FindAsync(request.Id);

                if (problem == null)
                    throw new DomainException(message: "Problem not found.", errorCode: ErrorCode.NotFound);

                if (problem.CreatedBy != IdentityProvider.Identity.UserId)
                    throw new DomainException(message: "Don't have authorization", errorCode: ErrorCode.UnAuthorized);

                Mapper.Map(request, problem);
                await Repository.UpdateAsync(problem);
            }

            await UnitOfWork.SaveChangesAsync();

            // check if whether system can get problem ID
            if (problem.Id == Guid.Empty)
                throw new DomainException(message: "Failed to retrieve Problem ID after save.", errorCode: ErrorCode.ServerError);

            // update category if changing
            if (request.CategoryIds != null && request.CategoryIds.Any())
            {
                await _problemCategoryService.UpdateProblemCategoriesAsync(problem.Id, request.CategoryIds);
            }

            // create new prompt or update prompt if changing
            if (!string.IsNullOrEmpty(request.Prompt))
            {
                await _storageService.UploadBytesAsync(problemFileName, _problemsContainerName, Encoding.ASCII.GetBytes(request.Prompt));
            }

            return problem.Id;
        }

        public async Task<bool> DeActiveProblemAsync(Guid id)
        {
            var authorId = IdentityProvider.Identity?.UserId;

            var existingProblem = await Repository.FindAsync(id);

            if (existingProblem == null)
                throw new DomainException("Problem not found");

            if (existingProblem.CreatedBy != authorId)
                throw new DomainException("You are not the owner of this problem");

            await Repository.DeleteAsync(existingProblem);
            await UnitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<ListResult<ProblemResponse>> GetAllProblemsAsync(GetAllProblemRequest request)
        {
            var userId = IdentityProvider.Identity?.UserId;

            IQueryable<Problem> query = (await Repository.GetAllAsync())
                .Where(p => (p.IsPublic || p.CreatedBy == userId) && !(p is ProblemInClassroom) && !(p is ProblemInContest))
                .Include(p => p.ProblemCategories!).ThenInclude(pc => pc.Category!);

            var result = (await FilterProblems(query, request));

            var problems = await result.Queryable.ToListAsync();

            var listResult = Mapper.Map<ListResult<ProblemResponse>>(new ListResult<Problem>(problems, result.TotalCount));

            if (userId == null || userId == Guid.Empty || _currentUserRole != UserRole.Student)
            {
                return listResult;
            }

            return await UpdateResolveStatusOfProblemListResult(listResult, problems.Select(p => p.Id).ToList(), userId.Value);
        }

        public async Task<ListResult<ProblemResponse>> GetAllProblemsByCategoryAsync(Guid categoryId, GetAllProblemRequest request)
        {
            var userId = IdentityProvider.Identity?.UserId;

            IQueryable<Problem> query = (await Repository.GetAllAsync())
                .Where(p => (p.IsPublic || p.CreatedBy == userId) && !(p is ProblemInClassroom) && !(p is ProblemInContest))
                .Include(p => p.ProblemCategories!).ThenInclude(pc => pc.Category!);

            request.Filter.Categories = [categoryId.ToString()];

            var result = (await FilterProblems(query, request));

            var filteredProblems = await result.Queryable.ToListAsync();

            var listResult = Mapper.Map<ListResult<ProblemResponse>>(new ListResult<Problem>(filteredProblems, result.TotalCount));

            if (userId == null || userId == Guid.Empty || _currentUserRole != UserRole.Student)
            {
                return listResult;
            }

            return await UpdateResolveStatusOfProblemListResult(listResult, filteredProblems.Select(p => p.Id).ToList(), userId.Value);
        }

        public async Task<ProblemAnalysicResponse> GetProblemsInteractionAnalysicByAuthorAsync(Guid authorId)
        {
            try
            {
                var problems = await Repository
                    .Where(p => p.CreatedBy == authorId && !p.IsDeleted && !(p is ProblemInContest))
                    .Include(p => p.Submissions!)
                    .Include(p => (p as ProblemInClassroom)!.Parent!)
                        .ThenInclude(p => p.ProblemCategories!)
                            .ThenInclude(pc => pc.Category)
                    .Include(p => p.ProblemCategories!)
                        .ThenInclude(pc => pc.Category!)
                    .ToListAsync();

                if (problems.Count == 0)
                {
                    return new ProblemAnalysicResponse
                    {
                        MyProblems = 0,
                        TotalProblems = 0,
                        MostAttemptedCount = 0,
                        MostAttemptedProblem = "N/A",
                        ActiveStudents = 0,
                        ActiveStudentsGrowth = 0,
                        PopularCategory = null,
                        PopularCategoryAttempt = 0
                    };
                }

                var totalProblems = problems.Count;

                var previousWeekCount = await _submissionRepository
                   .Where(s => s.CreatedDate >= DateTime.UtcNow.AddDays(-14) && s.CreatedDate < DateTime.UtcNow.AddDays(-7)
                               && !(s.Problem is ProblemInContest) && s.Problem!.CreatedBy == authorId)
                   .Select(s => s.UserId)
                   .Distinct()
                   .CountAsync();

                var currentWeekCount = await _submissionRepository
                    .Where(s => s.CreatedDate >= DateTime.UtcNow.AddDays(-7)
                                && !(s.Problem is ProblemInContest)
                                && s.Problem!.CreatedBy == authorId)
                    .Select(s => s.UserId)
                    .Distinct()
                    .CountAsync();

                double growthStudent = 0;

                if (previousWeekCount == 0 && currentWeekCount > 0)
                {
                    growthStudent = 100.0;
                }
                else if (previousWeekCount > 0)
                {
                    growthStudent = ((currentWeekCount - previousWeekCount) / (double)previousWeekCount) * 100.0;
                }

                if (growthStudent < 0) growthStudent = 0;

                var mostAttemptedProblem = problems
                    .Where(p => p.Submissions != null && p.Submissions.Count > 0)
                    .Select(p => new { Problem = p, Attempts = p.Submissions!.Count })
                    .OrderByDescending(p => p.Attempts)
                    .FirstOrDefault();

                int activeStudents = await _submissionRepository
                    .Where(s => problems.Select(p => p.Id).Contains(s.ProblemId))
                    .Select(s => s.UserId)
                    .Distinct()
                    .CountAsync();

                var categoryAttempts = problems
                   .Where(p => p.ProblemCategories != null && p.ProblemCategories.Count > 0)
                   .SelectMany(p => p.ProblemCategories!)
                   .GroupBy(pc => new { pc.Category!.Id, pc.Category.Name })
                   .Select(group => new { CategoryId = group.Key.Id, Category = group.Key.Name, Attempts = group.Count() })
                   .OrderByDescending(g => g.Attempts)
                   .FirstOrDefault();

                return new ProblemAnalysicResponse
                {
                    MyProblems = totalProblems,
                    TotalProblems = problems.Count,
                    MostAttemptedCount = mostAttemptedProblem?.Attempts ?? 0,
                    MostAttemptedProblem = mostAttemptedProblem?.Problem.Name ?? "N/A",
                    ActiveStudents = activeStudents,
                    ActiveStudentsGrowth = Math.Round(growthStudent, 2),
                    PopularCategory = categoryAttempts != null ? new Core.ViewModels.Responses.Category.CategoryResponse
                    {
                        Id = categoryAttempts.CategoryId,
                        Name = categoryAttempts.Category
                    } : null,
                    PopularCategoryAttempt = categoryAttempts?.Attempts ?? 0
                };
            }
            catch (DomainException e)
            {
                throw new DomainException(e.Message);
            }
        }

        public async Task<ProblemDifficultyResponse> GetProblemDifficultyDistributionByAuthorAsync(Guid authorId)
        {
            var problems = await Repository
                .Where(p => p.CreatedBy == authorId && !p.IsDeleted && !(p is ProblemInContest))
                .ToListAsync();
            int totalProblems = problems.Count;
            if (totalProblems == 0)
            {
                ProblemDifficulty emptyDiffLevel = new ProblemDifficulty
                {
                    NumberOfItems = 0,
                    Percentage = 0,
                };
                return new ProblemDifficultyResponse { EasyPercentage = emptyDiffLevel, MediumPercentage = emptyDiffLevel, HardPercentage = emptyDiffLevel };
            }
            double easyCount = problems.Count(p => p.DifficultyLevel == DifficultyLevel.Easy);
            double mediumCount = problems.Count(p => p.DifficultyLevel == DifficultyLevel.Medium);
            double hardCount = problems.Count(p => p.DifficultyLevel == DifficultyLevel.Hard);
            var response = new ProblemDifficultyResponse
            {
                EasyPercentage = new ProblemDifficulty
                {
                    Percentage = (easyCount / totalProblems) * 100.0,
                    NumberOfItems = easyCount
                },
                MediumPercentage = new ProblemDifficulty
                {
                    Percentage = (mediumCount / totalProblems) * 100.0,
                    NumberOfItems = mediumCount
                },
                HardPercentage = new ProblemDifficulty
                {
                    Percentage = (hardCount / totalProblems) * 100.0,
                    NumberOfItems = hardCount
                }
            };
            return response;
        }

        public async Task<List<InteractionTrendResponse>> GetStudentInteractionTrendByAuthorAsync(Guid authorId)
        {
            var startDate = DateTime.UtcNow.Date.AddDays(-6);
            var endDate = DateTime.UtcNow.Date;

            var allDays = Enumerable.Range(0, 7)
                .Select(offset => startDate.AddDays(offset))
                .ToDictionary(date => date, date => new InteractionTrendResponse
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    Day = date.ToString("ddd"),
                    Attempts = 0
                });

            var submissions = await _submissionRepository
                .Where(s => s.Problem!.CreatedBy == authorId
                            && !(s.Problem is ProblemInContest)
                            && !s.Problem.IsDeleted
                            && s.CreatedDate.Date >= startDate
                            && s.CreatedDate.Date <= endDate)
                .GroupBy(s => s.CreatedDate.Date)
                .Select(group => new { Date = group.Key, Attempts = group.Count() })
                .ToListAsync();

            foreach (var submission in submissions)
            {
                if (allDays.ContainsKey(submission.Date))
                {
                    allDays[submission.Date].Attempts = submission.Attempts;
                }
            }
            return allDays.Values.OrderBy(d => d.Date).ToList();
        }

        private static ResolvedStatus GetResolvedStatus(Submission? submission)
        {
            return submission == null ? ResolvedStatus.NotAttempted :
                submission.Grading?.IsPassed == true ? ResolvedStatus.Solved : ResolvedStatus.Attempted;
        }

        private async Task<(IQueryable<Problem> Queryable, int TotalCount)> FilterProblems(IQueryable<Problem> query, GetAllProblemRequest request)
        {
            var userId = IdentityProvider.Identity?.UserId;

            Expression<Func<Problem, bool>> combinedFilter = problem => true;
            var baseFilter = base.GetFilterExpressionForGetAll(request);
            combinedFilter = baseFilter != null ? combinedFilter.AndAlso(baseFilter) : combinedFilter;

            var filters = request.Filter.BuildFiltersSafely(_filterFactory);

            List<string> categoryNames = new();
            List<string> statusFilters = new();

            foreach (var filter in filters)
            {
                switch (filter.FieldName)
                {
                    case nameof(request.Filter.Categories):
                        categoryNames = request.Filter.Categories?.ToList() ?? [];
                        continue;

                    case nameof(request.Filter.Status):
                        statusFilters = request.Filter.Status?.ToList() ?? [];
                        continue;

                    default:
                        var filterExpression = filter.BuildExpression<Problem>();
                        combinedFilter = combinedFilter.AndAlso(filterExpression);
                        break;
                }
            }

            query = query.Where(combinedFilter);

            if (categoryNames.Count > 0)
            {
                var problemCategoriesGroup = await (await _problemCategoryRepository.GetAllAsync())
                    .GroupBy(pc => pc.ProblemId)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(pc => pc.Category!.Name).ToList()
                    })
                    .ToListAsync();
                var problemIdsInCategories = problemCategoriesGroup.Where(pcg => categoryNames.All(ci => pcg.Value.Contains(ci)))
                    .Select(pcg => pcg.Key)
                    .Distinct()
                    .ToList();

                query = query.Where(problem => problemIdsInCategories.Contains(problem.Id));
            }

            if (statusFilters.Count > 0 && userId.HasValue && _currentUserRole == UserRole.Student)
            {
                var submissionRepository = UnitOfWork.GetRepositoryByEntityType<Submission>();

                var submissionQuery = submissionRepository
                    .Where(s => s.UserId == userId)
                    .Include(s => s.Grading)
                    .GroupBy(s => s.ProblemId)
                    .Select(group => new
                    {
                        ProblemId = group.Key,
                        IsSolved = group.Any(s => s.Grading != null && s.Grading.IsPassed),
                        IsAttempted = group.All(s => s.Grading != null && !s.Grading.IsPassed)
                    });

                List<Guid> filteredProblemIds = new();

                if (statusFilters.Contains(ResolvedStatus.Solved.ToString()))
                {
                    var solvedIds = await submissionQuery
                        .Where(s => s.IsSolved)
                        .Select(s => s.ProblemId)
                        .ToListAsync();

                    filteredProblemIds.AddRange(solvedIds);
                }

                if (statusFilters.Contains(ResolvedStatus.Attempted.ToString()))
                {
                    var attemptedIds = await submissionQuery
                        .Where(s => s.IsAttempted)
                        .Select(s => s.ProblemId)
                        .ToListAsync();

                    filteredProblemIds.AddRange(attemptedIds);
                }

                if (statusFilters.Contains(ResolvedStatus.NotAttempted.ToString()))
                {
                    var attemptedOrSolvedIds = await submissionQuery
                        .Select(s => s.ProblemId)
                        .ToListAsync();

                    var notAttemptedIds = await query
                        .Where(problem => !attemptedOrSolvedIds.Contains(problem.Id))
                        .Select(problem => problem.Id)
                        .ToListAsync();

                    filteredProblemIds.AddRange(notAttemptedIds);
                }

                query = query.Where(problem => filteredProblemIds.Contains(problem.Id));
            }

            request.Asc ??= false;

            query = string.IsNullOrEmpty(request.SortField)
                        ? query.OrderByDescending(p => p.CreatedDate)
                        : query.OrderDynamic(request.SortField, request.Asc.Value);

            var totalCount = await query.CountAsync();

            if (request.PageIndex is not null && request.PageSize > 0)
            {
                var skip = (request.PageIndex - 1) * request.PageSize;
                skip = Math.Max(0, skip.Value);
                query = query.Skip(skip.Value).Take(request.PageSize);
            }

            return (query, totalCount);
        }

        private async Task<ListResult<ProblemResponse>> UpdateResolveStatusOfProblemListResult(ListResult<ProblemResponse> list, List<Guid> problemIds, Guid userId)
        {
            var finalProblemIds = await _problemInClassroomRepository
                                        .Where(p => p.ParentId.HasValue && problemIds.Contains(p.ParentId.Value))
                                        .Select(p => p.Id)
                                        .Union(problemIds)
                                        .ToListAsync();

            var submissions = await _submissionRepository
                .Where(s => finalProblemIds.Contains(s.ProblemId) && s.UserId == userId)
                .Include(s => s.Grading)
                .GroupBy(s => s.ProblemId)
                .Select(group => group.OrderByDescending(s => s.UpdatedDate).FirstOrDefault())
                .ToListAsync();

            foreach (var response in list.Items)
            {
                var submission = submissions.FirstOrDefault(s => s!.ProblemId == response.Id);
                response.ResolvedStatus = GetResolvedStatus(submission);
            }

            return list;
        }

        public async Task<List<ProblemResponse>> ImportProblemsToTopicAsync(Guid topicId, ImportProblemsRequest request)
        {
            try
            {
                var topic = await _topicRepository
                    .Where(t => t.Id == topicId)
                    .Include(t => t.Problems)
                    .FirstOrDefaultAsync();

                if (topic is not null && topic.IsExamMode && topic.Problems!.Count > 0)
                {
                    throw new DomainException("Cannot import more problems to exam topic", ErrorCode.BadRequest);
                }

                var userId = IdentityProvider.Identity.UserId;

                var problemToImportIds = request.Problems.Select(p => p.Id).ToList();
                var problemsToImport = await Repository.Where(p => problemToImportIds.Contains(p.Id)).ToListAsync();

                var problemsInClassroom = new List<ProblemInClassroom>();

                foreach (var item in request.Problems)
                {
                    var problem = problemsToImport.First(p => p.Id == item.Id);

                    var problemInClassroom = Mapper.Map<ProblemInClassroom>(problem);
                    problemInClassroom.ParentId = problem.Id;
                    problemInClassroom.Point = item.Point;
                    problemInClassroom.TopicId = topicId;
                    problemInClassroom.CreatedBy = userId;
                    problemInClassroom.UpdatedBy = userId;
                    problemInClassroom.CreatedDate = DateTime.Now;
                    problemInClassroom.UpdatedDate = DateTime.Now;

                    await _problemInClassroomRepository.AddAsync(problemInClassroom);
                    problemsInClassroom.Add(problemInClassroom);
                }

                await UnitOfWork.SaveChangesAsync();

                return Mapper.Map<List<ProblemResponse>>(problemsInClassroom);
            }
            catch
            {
                throw new DomainException($"Fail to import problems to topic {topicId}");
            }
        }

        public async Task<List<ProblemResponse>> ImportProblemsToContestAsync(Guid contestId, ImportProblemsRequest request)
        {
            try
            {
                var userId = IdentityProvider.Identity.UserId;

                var problemToImportIds = request.Problems.Select(p => p.Id).ToList();
                var problemsToImport = await Repository.Where(p => problemToImportIds.Contains(p.Id)).ToListAsync();

                var problemsInContest = new List<ProblemInContest>();

                foreach (var item in request.Problems)
                {
                    var problem = problemsToImport.First(p => p.Id == item.Id);

                    var problemInContest = Mapper.Map<ProblemInContest>(problem);
                    problemInContest.ParentId = problem.Id;
                    problemInContest.Point = item.Point;
                    problemInContest.ContestId = contestId;
                    problemInContest.CreatedBy = userId;
                    problemInContest.UpdatedBy = userId;
                    problemInContest.CreatedDate = DateTime.Now;
                    problemInContest.UpdatedDate = DateTime.Now;
                    problemInContest.SQLSolution = problem.SQLSolution;

                    await _problemInContestRepository.AddAsync(problemInContest);
                    problemsInContest.Add(problemInContest);
                }

                await UnitOfWork.SaveChangesAsync();

                return Mapper.Map<List<ProblemResponse>>(problemsInContest);
            }
            catch
            {
                throw new DomainException($"Fail to import problems to topic {contestId}");
            }
        }

        public async Task<ListResult<ProblemResponse>> GetAssignableProblemsForTopicAsync(Guid topicId, GetAllProblemRequest request)
        {
            var userId = IdentityProvider.Identity?.UserId;

            IQueryable<Guid> existingInTopicProblemIds = (await Repository.GetAllAsync())
                .Where(p => p is ProblemInClassroom && (p as ProblemInClassroom)!.TopicId == topicId)
                .Select(p => p.ParentId!.Value);

            IQueryable<Problem> query = (await Repository.GetAllAsync())
                .Where(p => (p.IsPublic || p.CreatedBy == userId)
                            && !(p is ProblemInClassroom) && !(p is ProblemInContest)
                            && !existingInTopicProblemIds.Contains(p.Id))
                .Include(p => p.ProblemCategories!).ThenInclude(pc => pc.Category!);

            var result = await FilterProblems(query, request);

            var problems = await result.Queryable.ToListAsync();

            return Mapper.Map<ListResult<ProblemResponse>>(new ListResult<Problem>(problems, result.TotalCount));
        }

        public async Task<ListResult<ProblemResponse>> GetAssignableProblemsForContestAsync(Guid contestId, GetAllProblemRequest request)
        {
            var userId = IdentityProvider.Identity?.UserId;

            IQueryable<Guid> existingInContestProblemIds = (await Repository.GetAllAsync())
                .Where(p => p is ProblemInContest && (p as ProblemInContest)!.ContestId == contestId)
                .Select(p => p.ParentId!.Value);

            IQueryable<Problem> query = (await Repository.GetAllAsync())
                .Where(p => (p.IsPublic || p.CreatedBy == userId)
                            && !(p is ProblemInClassroom) && !(p is ProblemInContest)
                            && !existingInContestProblemIds.Contains(p.Id))
                .Include(p => p.ProblemCategories!).ThenInclude(pc => pc.Category!);

            var result = await FilterProblems(query, request);

            var problems = await result.Queryable.ToListAsync();

            return Mapper.Map<ListResult<ProblemResponse>>(new ListResult<Problem>(problems, result.TotalCount));
        }

        public async Task<bool> RemoveProblemFromTopicAsync(Guid topicId, Guid problemId)
        {
            var userId = IdentityProvider.Identity.UserId;

            var problemToDelete = await _problemInClassroomRepository
                .Where(p => p.Id == problemId && p.TopicId == topicId)
                .FirstOrDefaultAsync();

            if (problemToDelete is not null && problemToDelete.CreatedBy == userId)
            {
                await _problemInClassroomRepository.HardDeleteAsync(problemToDelete);
                await UnitOfWork.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<bool> RemoveProblemFromContestAsync(Guid contestId, Guid problemId)
        {
            var userId = IdentityProvider.Identity.UserId;

            var problemToDelete = await _problemInContestRepository
                .Where(p => p.Id == problemId && p.ContestId == contestId)
                .FirstOrDefaultAsync();

            if (problemToDelete is not null && problemToDelete.CreatedBy == userId)
            {
                await _problemInContestRepository.HardDeleteAsync(problemToDelete);
                await UnitOfWork.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<List<PreviewProblemInContestResponse>> GetPreviewProblemsByContestAsync(Guid contestId, Guid? teamId = null)
        {
            var problems = await _problemInContestRepository
                .Where(p => p.ContestId == contestId)
                .Include(p => p.TestCases)
                .ToListAsync();
            var submissions = new List<Submission>();
            var submissionHistories = new List<SubmissionHistory>();

            var problemIds = problems.Select(p => p.Id).ToList();

            // if teamId has value, get submission of current team
            if (teamId.HasValue)
            {
                var userIds = await _teamInvolvementRepository
                    .Where(ti => ti.TeamId == teamId.Value)
                    .Select(ti => ti.MemberId)
                    .ToListAsync();

                submissions = await _submissionRepository
                    .Where(s => problemIds.Contains(s.ProblemId) && userIds.Contains(s.UserId))
                    .Include(s => s.Grading)
                    .Include(s => s.User)
                    .GroupBy(s => s.ProblemId)
                    .Select(s => s.OrderByDescending(si => si.Grading != null ? si.Grading.Score : -1).First())
                    .ToListAsync();

                submissionHistories = await _submissionHistoryRepository
                    .Where(sh => problemIds.Contains(sh.ProblemId) && userIds.Contains(sh.UserId))
                    .GroupBy(sh => new { sh.ProblemId, sh.UserId })
                    .Select(shg => shg.OrderByDescending(sh => sh.CreatedDate).First())
                    .ToListAsync();
            }
            else
            {
                // else get submission of current user
                var userId = IdentityProvider.Identity.UserId;
                submissions = await _submissionRepository
                        .Where(s => problemIds.Contains(s.ProblemId) && s.UserId == userId)
                        .Include(s => s.Grading)
                        .Include(s => s.User)
                        .ToListAsync();

                submissionHistories = await _submissionHistoryRepository
                    .Where(sh => problemIds.Contains(sh.ProblemId) && sh.UserId == userId)
                    .GroupBy(sh => new { sh.ProblemId, sh.UserId })
                    .Select(shg => shg.OrderByDescending(sh => sh.CreatedDate).First())
                    .ToListAsync();
            }

            var result = problems.Select(p => new PreviewProblemInContestResponse
            {
                Id = p.Id,
                Name = p.Name!,
                Point = p.Point!.Value,
                CreatedBy = p.CreatedBy,
                Difficulty = p.DifficultyLevel,
                Type = p.Type,
                ResolvedStatus = GetResolvedStatus(submissions.FirstOrDefault(s => s.ProblemId == p.Id)),
                Submission = GetPreviewSubmission(p)
            }).ToList();

            return result;

            PreviewSubmissionInContestResponse? GetPreviewSubmission(Problem problem)
            {
                var submission = submissions.FirstOrDefault(s => s.ProblemId == problem.Id);

                if (submission == null)
                {
                    return null;
                }

                var submissionHistory = submissionHistories.FirstOrDefault(sh => sh.ProblemId == problem.Id && sh.UserId == submission.UserId);

                return new PreviewSubmissionInContestResponse
                {
                    Id = submission.Id,
                    SubmittedBy = submission.User?.Name ?? string.Empty,
                    SubmittedAt = submission.CreatedDate,
                    TestCasesPassed = submissionHistory != null ? submissionHistory.TotalPassedTestCases : 0,
                    TotalTestCases = submissionHistory != null ? submissionHistory.TotalTestCases : 0,
                    Score = submission.Grading != null ? submission.Grading!.Score : 0
                };
            }
        }

        public async Task<List<StatisticResponse>> GetProblemDifficultyStatsAsync(DateTime from, DateTime to)
        {
            var query = Repository
                .Where(p => p.CreatedDate >= from && p.CreatedDate <= to)
                .GroupBy(p => p.DifficultyLevel)
                .Select(g => new StatisticResponse
                {
                    Name = g.Key.ToString(),
                    Value = g.Count()
                });

            return await query.ToListAsync();
        }

    }
}