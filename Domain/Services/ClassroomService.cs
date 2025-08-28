using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Entities;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Classroom;
using Core.ViewModels.Responses.Classroom;
using Core.ViewModels.Responses.User;
using DevExpress.Data.Linq.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class ClassroomService : ServiceBase<Classroom, ClassroomRequest, ClassroomResponse, GetAllClassroomRequest>, IClassroomService
    {
        private readonly IExcelService _excelService;
        private readonly IClassroomStudentService _classroomStudentService;
        private readonly IRepository<Topic> _topicRepository;
        private readonly IRepository<Submission> _submissionRepository;
        private readonly IRepository<ClassroomStudent> _classroomStudentRepository;
        private readonly IGradingService _gradingService;
        private readonly UserManager<User> _userManager;
        private readonly IRepository<ClassroomTopic> _classroomTopicRepository;
        private readonly IRepository<ProblemInClassroom> _problemInClassroomRepository;
        public ClassroomService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            IExcelService excelService,
            IClassroomStudentService classroomStudentService,
            IGradingService gradingService,
            UserManager<User> userManager
            ) : base(coreProvider, unitOfWork)
        {
            _excelService = excelService;
            _classroomStudentService = classroomStudentService;
            _gradingService = gradingService;
            _userManager = userManager;
            _classroomStudentRepository = UnitOfWork.GetRepositoryByEntityType<ClassroomStudent>();
            _classroomTopicRepository = UnitOfWork.GetRepositoryByEntityType<ClassroomTopic>();
            _topicRepository = UnitOfWork.GetRepositoryByEntityType<Topic>();
            _submissionRepository = UnitOfWork.GetRepositoryByEntityType<Submission>();
            _problemInClassroomRepository = UnitOfWork.GetRepositoryByEntityType<ProblemInClassroom>();
        }
        protected override IQueryable<Classroom> ApplyGetAllOperator(IQueryable<Classroom> query)
        {
            return query.Where(Classroom => !Classroom.IsDeleted);
        }

        protected override IQueryable<Classroom> ApplyGetByIdOperator(IQueryable<Classroom> query)
        {
            return query.Where(Classroom => !Classroom.IsDeleted);
        }

        public async Task<ClassroomWithTopicsResponse?> GetClassroomWithTopicsByIdAsync(Guid id)
        {
            var classroom = await Repository.Where(c => c.Id == id)
                .Include(c => c.ClassroomTopics!)
                .ThenInclude(ct => ct.Topic!)
                .ThenInclude(t => t.Problems)
                .FirstOrDefaultAsync();

            return Mapper.Map<ClassroomWithTopicsResponse>(classroom);
        }

        public async Task<Guid> CreateOrUpdateAsync(ClassroomRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new DomainException("Classroom name should not be empty");

            Classroom classroom;

            if (request.Id is not null)
            {
                classroom = await Repository.FindAsync(request.Id);
                if (classroom is not null)
                {
                    Mapper.Map(request, classroom);
                    await Repository.UpdateAsync(classroom);
                }
                await UnitOfWork.SaveChangesAsync();
            }
            else
            {
                classroom = Mapper.Map<Classroom>(request);
                await Repository.AddAsync(classroom);
                await UnitOfWork.SaveChangesAsync();
            }

            return classroom!.Id;
        }

        public async Task<bool> DeActiveClassroomAsync(Guid id)
        {
            var existingClassroom = await Repository.FindAsync(id);
            if (existingClassroom is not null && existingClassroom.CreatedBy == IdentityProvider.Identity.UserId)
            {
                await Repository.HardDeleteAsync(existingClassroom);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> CheckNoDuplicateClassAsync(string newClassName)
        {
            if (string.IsNullOrWhiteSpace(newClassName))
                throw new DomainException("Classroom name should not be empty");
            var existingClassroom = await Repository.FirstOrDefaultAsync(c => c.Name == newClassName && c.CreatedBy == IdentityProvider.Identity.UserId && !c.IsDeleted);

            if (existingClassroom is not null)
                throw new DomainException($"A classroom with the name '{newClassName}' already exists in your class list.");
            return true;
        }

        public async Task<bool> ImportStudentsAsync(Guid classroomId, IFormFile studentListFile)
        {
            try
            {
                var studentEmails = await _excelService.GetStudentEmailsFromExcelFileAsync(studentListFile);
                return await _classroomStudentService.ImportStudentsToClassByEmailAsync(classroomId, studentEmails, IdentityProvider.Identity.UserId);
            }
            catch
            {
                throw new DomainException($"Fail to import students to classroom Id: {classroomId}");
            }
        }

        public async Task<bool> RemoveStudentsAsync(Guid classroomId, Guid studentId)
        {
            try
            {
                return await _classroomStudentService.RemoveStudentFromClassroomAsync(classroomId, studentId);
            }
            catch
            {
                throw new DomainException($"Fail to remove student {studentId} from classroom Id {classroomId}");
            }
        }

        public async Task<List<StudentResponse>> GetStudentsByClassAsync(Guid classId)
        {
            var classroom = await Repository.FirstOrDefaultAsync(c => c.Id == classId && !c.IsDeleted);
            if (classroom == null)
            {
                throw new DomainException($"Classroom with ID '{classId}' not found.");
            }

            var classroomStudents = await _classroomStudentRepository
                .Where(cs => cs.ClassroomId == classroom.Id)
                .Include(cs => cs.Student)
                .ToListAsync();

            var classroomTopicIds = await Repository
             .Where(c => c.Id == classId && !c.IsDeleted)
             .SelectMany(c => c.ClassroomTopics!)
             .Select(ct => ct.TopicId)
             .ToListAsync();

            var problemIds = await _topicRepository
                .Where(t => classroomTopicIds.Contains(t.Id))
                .Include(t => t.Problems)
                .SelectMany(t => t.Problems!)
                .Select(p => p.Id)
                .ToListAsync();

            var submissions = await _submissionRepository
                .Where(s => problemIds.Contains(s.ProblemId))
                .ToListAsync();

            var problemCounts = submissions
            .GroupBy(s => s.UserId)
            .ToDictionary(group => group.Key, group => group.Count());

            var students = classroomStudents.Select(cs => new StudentResponse
            {
                StudentId = cs.Student!.Id,
                StudentName = cs.Student.Name,
                StudentCode = cs.Student.Code,
                DateJoinClass = cs.CreatedDate,
                NumberOfDoneProblem = problemCounts.ContainsKey(cs.Student.Id) ? problemCounts[cs.Student.Id] : 0
            }).ToList();

            return students;
        }

        public async Task<List<TopicProgressResponse>> GetTopicProgressByClassroomAsync(Guid classroomId)
        {
            var topicIds = await _topicRepository
                .Where(t => t.ClassroomTopics!.Any(ct => ct.ClassroomId == classroomId))
                .Select(t => t.Id)
                .ToListAsync();

            if (topicIds.Count == 0)
            {
                var studentProgressList = await GetStudentProgressByTopic(classroomId, Guid.Empty);
                return new List<TopicProgressResponse>
                {
                    new TopicProgressResponse
                    {
                        TopicId = Guid.Empty,
                        TopicName = "No Topics Available",
                        StudentProgresses = studentProgressList
                    }
                };
            }

            var topics = await _topicRepository
                .Where(t => topicIds.Contains(t.Id))
                .Include(t => t.Problems)
                .ToListAsync();

            var topicProgressList = new List<TopicProgressResponse>();

            foreach (var topic in topics)
            {
                var studentProgressList = await GetStudentProgressByTopic(classroomId, topic.Id);
                topicProgressList.Add(new TopicProgressResponse
                {
                    TopicId = topic.Id,
                    TopicName = topic.Name!,
                    StudentProgresses = studentProgressList
                });
            }

            return topicProgressList;
        }

        public async Task<List<ClassroomPreviewResponse>> GetAllClassroomPreviewsByInstructorAsync(Guid instructorId)
        {
            try
            {
                var classrooms = await Repository
                    .Where(c => c.CreatedBy == instructorId && !c.IsDeleted)
                    .Include(c => c.ClassroomStudents)
                    .Include(c => c.ClassroomTopics)
                    .ToListAsync();

                var classDetails = new List<ClassroomPreviewResponse>();

                foreach (var classroom in classrooms)
                {
                    var studentIds = await _classroomStudentRepository
                        .Where(cs => cs.ClassroomId == classroom.Id)
                        .Select(cs => cs.StudentId)
                        .ToListAsync();

                    var topicIds = await _classroomTopicRepository
                        .Where(ct => ct.ClassroomId == classroom.Id)
                        .Include(ct => ct.Topic)
                        .Select(ct => ct.TopicId)
                        .ToListAsync();

                    var problemIds = await _topicRepository
                        .Where(tp => topicIds.Contains(tp.Id))
                        .Include(tp => tp.Problems)
                        .SelectMany(t => t.Problems!)
                        .Select(p => p.Id)
                        .ToListAsync();

                    var totalProblems = problemIds.Count;

                    if (studentIds.Count == 0 || topicIds.Count == 0 || totalProblems == 0)
                    {
                        classDetails.Add(new ClassroomPreviewResponse
                        {
                            Id = classroom.Id,
                            Name = classroom.Name,
                            Semester = classroom.Name!.Length >= 4 ? classroom.Name[^4..] : "N/A",
                            StartDate = classroom.CreatedDate,
                            TotalStudent = studentIds.Count,
                            NumberOfTopic = topicIds.Count,
                            Progress = 0,
                            TotalProblem = totalProblems
                        });
                        continue;
                    }

                    var totalSubmissions = totalProblems * studentIds.Count;

                    var totalPassedSubmissions = await _submissionRepository
                        .Where(s => studentIds.Contains(s.UserId) &&
                                problemIds.Contains(s.ProblemId) &&
                                s.Grading != null && s.Grading.IsPassed)
                        .CountAsync();

                    var progress = totalProblems > 0 ? Math.Round((double)totalPassedSubmissions / totalSubmissions * 100.0, 2) : 0.0;

                    classDetails.Add(new ClassroomPreviewResponse
                    {
                        Id = classroom.Id,
                        Name = classroom.Name,
                        Semester = classroom.Name!.Length >= 4 ? classroom.Name[^4..] : "N/A",
                        StartDate = classroom.CreatedDate,
                        TotalStudent = classroom.ClassroomStudents?.Count ?? 0,
                        NumberOfTopic = classroom.ClassroomTopics?.Count ?? 0,
                        Progress = Math.Round(progress, 2),
                        TotalProblem = totalProblems
                    });
                }

                return classDetails;
            }
            catch (Exception ex)
            {
                throw new DomainException($"Failed to retrieve class details for instructor {instructorId}: {ex.Message}", ex.Message);
            }
        }

        public async Task<List<ClassroomPreviewResponse>> GetAllClassroomPreviewsByStudentAsync(Guid studentId)
        {
            try
            {
                var studentClasses = await _classroomStudentRepository
                    .Where(cs => cs.StudentId == studentId)
                    .Include(cs => cs.Classroom!)
                    .ThenInclude(cs => cs.ClassroomStudents!)
                    .ToListAsync();

                var classDetails = new List<ClassroomPreviewResponse>();

                foreach (var classStudent in studentClasses)
                {
                    var classroom = classStudent.Classroom;
                    if (classroom == null) continue;

                    var topicIds = await _classroomTopicRepository
                        .Where(ct => ct.ClassroomId == classroom.Id)
                        .Select(ct => ct.TopicId)
                        .ToListAsync();

                    var problemIds = await _topicRepository
                        .Where(tp => topicIds.Contains(tp.Id))
                        .Include(tp => tp.Problems)
                        .SelectMany(t => t.Problems!)
                        .Select(p => p.Id)
                        .ToListAsync();

                    var totalProblems = problemIds.Count;

                    var passedProblems = await _submissionRepository
                        .Where(s => problemIds.Contains(s.ProblemId) && s.UserId == studentId && s.Grading != null && s.Grading.IsPassed)
                        .Select(s => s.ProblemId)
                        .Distinct()
                        .CountAsync();

                    var progress = totalProblems > 0 ? ((double)passedProblems / totalProblems) * 100.0 : 0.0;
                    var instructorName = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == classroom.CreatedBy);
                    classDetails.Add(new ClassroomPreviewResponse
                    {
                        Id = classroom.Id,
                        Name = classroom.Name,
                        Semester = classroom.Name!.Length >= 4 ? classroom.Name[^4..] : "N/A",
                        StartDate = classStudent.CreatedDate,
                        TotalStudent = classroom.ClassroomStudents?.Count ?? 0,
                        NumberOfTopic = topicIds?.Count ?? 0,
                        Progress = Math.Round(progress, 2),
                        InstructorName = !string.IsNullOrWhiteSpace(instructorName!.Name) ? instructorName!.Name : "N/A",
                        TotalProblem = totalProblems
                    });
                }

                return classDetails;
            }
            catch (Exception ex)
            {
                throw new DomainException($"Failed to retrieve class details for student {studentId}: {ex.Message}", ex.Message);
            }
        }

        public async Task<ClassroomWithStudentsPerfomanceResponse?> GetClassroomWithStudentsPerfomanceByIdAsync(Guid id)
        {
            var classroom = await Repository.Where(c => c.Id == id).FirstOrDefaultAsync();

            if (classroom is null) return null;

            var classrooms = await Repository.Where(c => c.Id == id)
                .Include(c => c.ClassroomTopics!)
                .ThenInclude(ct => ct.Topic!)
                .ThenInclude(t => t.Problems)
                .Include(c => c.ClassroomStudents!)
                .ThenInclude(cs => cs.Student).FirstAsync();

            var studentIds = classrooms.ClassroomStudents!.Select(ct => ct.StudentId).ToList();
            var problemIds = classrooms.ClassroomTopics!
                .SelectMany(ct => ct.Topic?.Problems ?? [])
                .Select(p => p.Id)
                .ToList();

            var totalProblems = problemIds.Count;
            var totalSolvedSubmissionsInClass = await _gradingService.GetTotalFilteredGradingsAsync(
                g => studentIds.Contains(g.Submission!.UserId)
                    && problemIds.Contains(g.Submission!.ProblemId)
                    && g.IsPassed
            );

            var totalAttemptedSubmissionsInClass = await _gradingService.GetTotalFilteredGradingsAsync(
                g => studentIds.Contains(g.Submission!.UserId)
                     && problemIds.Contains(g.Submission!.ProblemId)
                     && !g.IsPassed
            );

            var totalNotAttemptedProblemsInClass = totalProblems * studentIds.Count -
                                                    totalSolvedSubmissionsInClass -
                                                    totalAttemptedSubmissionsInClass;

            var response = Mapper.Map<ClassroomWithStudentsPerfomanceResponse>(classroom);
            response.TotalSolvedProblems = totalSolvedSubmissionsInClass;
            response.TotalAttemptedProblems = totalAttemptedSubmissionsInClass;
            response.TotalNotAttemptedProblems = totalNotAttemptedProblemsInClass;

            return response;
        }

        public async Task<List<ClassroomLeaderboardResponse>> GetClassroomLeaderboardAsync(Guid classroomId)
        {
            try
            {
                var studentsInClass = await _classroomStudentRepository
                .Where(cs => cs.ClassroomId == classroomId)
                .Include(cs => cs.Student)
                .ToListAsync();

                var studentIds = studentsInClass.Select(cs => cs.StudentId).ToList();

                var topicIds = await Repository
                    .Where(c => c.Id == classroomId && !c.IsDeleted)
                    .SelectMany(c => c.ClassroomTopics!)
                    .Select(ct => ct.TopicId)
                    .ToListAsync();

                var problemIds = await _problemInClassroomRepository
                    .Where(p => topicIds.Contains(p.TopicId))
                    .Select(p => p.Id)
                    .ToListAsync();

                int totalProblemsInClass = problemIds.Count;

                var studentSubmissions = await _submissionRepository
                    .Where(s => studentIds.Contains(s.UserId) && problemIds.Contains(s.ProblemId))
                    .Include(s => s.Grading)
                    .Where(s => s.Grading != null)
                    .ToListAsync();

                var leaderboardData = studentIds.Select(studentId =>
                {
                    var submissions = studentSubmissions.Where(s => s.UserId == studentId).ToList();
                    var problemsSolved = submissions.Count(s => s.Grading!.IsPassed);
                    var totalScore = submissions.Where(s => s.Grading!.IsPassed).Sum(s => s.Grading!.Score);

                    var student = studentsInClass.First(cs => cs.StudentId == studentId).Student;

                    return new ClassroomLeaderboardResponse
                    {
                        StudentId = student!.Id,
                        StudentName = student.Name,
                        StudentCode = student.Code,
                        ProblemsSolved = $"{problemsSolved}/{totalProblemsInClass}",
                        Score = Math.Round(totalScore, 2)
                    };
                }).OrderByDescending(s => s.Score)
                  .ThenByDescending(s => int.Parse(s.ProblemsSolved!.Split('/')[0]))
                  .Select((s, index) => { s.Rank = index + 1; return s; })
                  .ToList();

                return leaderboardData;
            }

            catch (Exception ex)
            {
                throw new DomainException($"Failed to retrieve class leaderboard {classroomId}: {ex.Message}", ex.Message);
            }
        }

        public async Task<List<StudentTopicListResponse>> GetStudentTopicListAsync(Guid classroomId, Guid studentId)
        {
            try
            {
                var topicClassrooms = await _classroomTopicRepository
                    .Where(ct => ct.ClassroomId == classroomId)
                    .Include(ct => ct.Classroom)
                    .Include(ct => ct.Topic)
                    .ToListAsync();

                var topicIds = topicClassrooms.Select(ct => ct.TopicId).ToList();

                if (topicIds.Count == 0) return new List<StudentTopicListResponse>();

                var topicProblems = await _problemInClassroomRepository
                    .Where(p => topicIds.Contains(p.TopicId))
                    .Select(p => new ProblemInfo
                    {
                        Id = p.Id,
                        TopicId = p.TopicId,
                        Name = p.Name,
                        DifficultyLevel = p.DifficultyLevel
                    })
                    .ToListAsync();

                var totalProblemsByTopic = topicProblems
                    .Where(p => p.TopicId != Guid.Empty)
                    .GroupBy(p => p.TopicId!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var studentSubmissions = await _submissionRepository
                    .Where(s => s.UserId == studentId && topicProblems.Select(p => p.Id).Contains(s.ProblemId))
                    .Include(s => s.Grading)
                    .ToListAsync();

                var solvedProblemsByTopic = studentSubmissions
                 .Where(s => s.Grading != null && s.Grading.IsPassed && topicProblems.Any(p => p.Id == s.ProblemId))
                     .GroupBy(s => topicProblems.First(p => p.Id == s.ProblemId).TopicId!.Value)
                         .ToDictionary(g => g.Key, g => g.Select(s => s.ProblemId).Distinct().ToList());

                var attemptedProblemsByTopic = studentSubmissions
                 .Where(s => s.Grading != null && !s.Grading.IsPassed && topicProblems.Any(p => p.Id == s.ProblemId))
                     .GroupBy(s => topicProblems.First(p => p.Id == s.ProblemId).TopicId!.Value)
                         .ToDictionary(g => g.Key, g => g.Select(s => s.ProblemId).Distinct().ToList());

                var response = topicIds.Select(topicId =>
                {
                    List<ProblemInfo> problems = totalProblemsByTopic.ContainsKey(topicId)
                    ? totalProblemsByTopic[topicId]
                    : new List<ProblemInfo>();


                    var solvedProblems = solvedProblemsByTopic.ContainsKey(topicId)
                        ? solvedProblemsByTopic[topicId]
                        : new List<Guid>();

                    var attemptedProblems = attemptedProblemsByTopic.ContainsKey(topicId)
                        ? attemptedProblemsByTopic[topicId]
                        : new List<Guid>();

                    int totalProblems = problems.Count;
                    int solvedCount = solvedProblems.Count;
                    double progress = totalProblems > 0 ? Math.Round((double)solvedCount / totalProblems * 100.0, 2) : 0.0;

                    double averageDifficultyValue = problems.Count > 0
                        ? problems.Average(p => (int)p.DifficultyLevel)
                        : 0.0;

                    string averageDifficulty = averageDifficultyValue switch
                    {
                        <= 0.5 => "Easy",
                        <= 1.5 => "Medium",
                        _ => "Hard"
                    };

                    return new StudentTopicListResponse
                    {
                        TopicId = topicId,
                        TopicName = topicClassrooms.First(t => t.TopicId == topicId).Topic!.Name,
                        SolvedProblems = solvedCount,
                        TotalProblems = totalProblems,
                        ProgressPercentage = progress,
                        AverageDifficulty = averageDifficulty,
                        Problems = problems.Select(p => new TopicProblemResponse
                        {
                            ProblemId = p.Id,
                            ProblemName = p.Name,
                            Difficulty = p.DifficultyLevel,
                            ResolvedStatus = solvedProblems.Contains(p.Id) ? ResolvedStatus.Solved :
                                attemptedProblems.Contains(p.Id) ? ResolvedStatus.Attempted : ResolvedStatus.NotAttempted,
                        }).ToList()
                    };
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                throw new DomainException($"Failed to retrieve student topic progress for classroom {classroomId}: {ex.Message}", ex.Message);
            }
        }

        public async Task<StudentTopicProgressResponse> GetStudentProgressByClassroomAsync(Guid classroomId, Guid studentId)
        {
            var student = await _userManager.FindByIdAsync(studentId.ToString());
            if (student == null)
                throw new DomainException("Student not found.");

            var topicIds = await _classroomTopicRepository
                .Where(ct => ct.ClassroomId == classroomId)
                .Select(ct => ct.TopicId)
                .ToListAsync();

            var topics = await _topicRepository
                .Where(t => topicIds.Contains(t.Id))
                .Include(t => t.Problems)
                .ToListAsync();

            var problemIds = topics.SelectMany(t => t.Problems!).Select(p => p.Id).ToList();

            var submissions = await _submissionRepository
                .Where(s => s.UserId == studentId && problemIds.Contains(s.ProblemId))
                .Include(s => s.Grading)
                .ToListAsync();

            var problemResults = submissions
                .GroupBy(s => s.ProblemId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Score = g.Where(s => s.Grading != null).Sum(s => s.Grading!.Score),
                        Attempts = g.Count(),
                        LastSubmission = g.Max(s => s.CreatedDate),
                        Status = g.Any(s => s.Grading != null && s.Grading.IsPassed) ? "Accepted" : "Wrong Answer"
                    }
                );

            var totalProblems = problemIds.Count;
            var solvedProblems = problemResults.Count(kvp => kvp.Value.Status == "Accepted");

            var topicResponses = topics.Select(topic => new TopicProgressTrackingResponse
            {
                TopicId = topic.Id,
                TopicName = topic.Name!,
                IsExamMode = topic.IsExamMode,
                Problems = topic.Problems!.Select(problem =>
                {
                    problemResults.TryGetValue(problem.Id, out var result);
                    return new ProblemProgressResponse
                    {
                        ProblemId = problem.Id,
                        ProblemName = problem.Name!,
                        MaxScore = problem.Point!.Value,
                        ScoreEarned = result?.Score ?? 0,
                        Status = result?.Status ?? "Not Attempted",
                        Submissions = result?.Attempts ?? 0,
                        LastSubmitted = result?.LastSubmission
                    };
                }).ToList()
            }).ToList();

            return new StudentTopicProgressResponse
            {
                StudentId = studentId,
                StudentCode = student.Code,
                StudentName = student.Name,
                OverallProgress = totalProblems > 0 ? Math.Round((double)solvedProblems / totalProblems * 100, 2) : 0,
                Topics = topicResponses
            };
        }

        public async Task<byte[]> GetClassroomScoresAsync(Guid classroomId, string className)
        {
            var topics = await _topicRepository
                .Where(t => t.ClassroomTopics!.Any(ct => ct.ClassroomId == classroomId))
                .Include(t => t.Problems)
                .ToListAsync();

            var allProblemIds = topics.SelectMany(t => t.Problems!)
                .Select(p => p.Id)
                .Distinct()
                .ToList();

            var students = await _classroomStudentRepository
                .Where(cs => cs.ClassroomId == classroomId)
                .Include(cs => cs.Student)
                .Select(cs => cs.Student!)
                .ToListAsync();

            var submissions = await _submissionRepository
                .Where(s => allProblemIds.Contains(s.ProblemId) && students.Select(st => st.Id).Contains(s.UserId))
                .Include(s => s.Grading)
                .Include(s => s.Problem)
                .ToListAsync();

            var topicScores = new List<TopicScoreResponse>();

            foreach (var topic in topics)
            {
                var studentScores = new List<StudentScoreResponse>();

                foreach (var student in students)
                {
                    var problemScores = topic.Problems!
                        .Select(p =>
                        {
                            var submission = submissions
                                .FirstOrDefault(s => s.UserId == student.Id && s.ProblemId == p.Id);

                            return new ProblemScoreResponse
                            {
                                ProblemName = p.Name!,
                                MaxScore = p.Point ?? 0,
                                ScoreEarned = submission?.Grading?.Score ?? 0,
                                IsPassed = submission?.Grading?.IsPassed ?? false
                            };
                        })
                        .ToList();

                    double totalScore = problemScores.Sum(p => p.ScoreEarned);
                    double maxTotalScore = problemScores.Sum(p => p.MaxScore);
                    int problemsPassed = problemScores.Count(p => p.IsPassed);
                    int totalProblems = topic.Problems!.Count;

                    double progress = totalProblems > 0 ? (double)problemsPassed / totalProblems * 100 : 0;

                    studentScores.Add(new StudentScoreResponse
                    {
                        StudentId = student.Id,
                        StudentCode = student.Code,
                        StudentName = student.Name,
                        Scores = problemScores,
                        TotalScore = $"{totalScore} / {maxTotalScore}",
                        ScoreOutOf10 = maxTotalScore > 0 ? Math.Round((totalScore / maxTotalScore) * 10, 2) : 0,
                        Progress = $"{Math.Round(progress, 2)}%"
                    });
                }

                topicScores.Add(new TopicScoreResponse
                {
                    TopicName = topic.Name!,
                    StudentScores = studentScores
                });
            }


            return _excelService.ExportClassroomScores(className, topicScores);
        }

        private async Task<List<StudentProgressResponse>> GetStudentProgressByTopic(Guid classroomId, Guid topicId)
        {
            var problemIds = topicId == Guid.Empty
                ? new List<Guid>()
                : await _problemInClassroomRepository
                    .Where(p => p.TopicId == topicId)
                    .Select(p => p.Id)
                    .ToListAsync();

            var studentIds = await _classroomStudentRepository
                .Where(cs => cs.ClassroomId == classroomId)
                .Select(cs => cs.StudentId)
                .ToListAsync();

            var users = await _userManager.Users
                .Where(u => studentIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            var submissions = await _submissionRepository
                .Where(s => studentIds.Contains(s.UserId) && problemIds.Contains(s.ProblemId))
                .Include(s => s.Grading)
                .ToListAsync();

            var problemCount = problemIds.Count;
            var studentProgressList = new List<StudentProgressResponse>();

            foreach (var studentId in studentIds)
            {
                var studentSubmissions = submissions.Where(s => s.UserId == studentId).ToList();
                var problemSolved = studentSubmissions.Count(s => s.Grading != null && s.Grading.IsPassed);
                var totalScore = Math.Round(studentSubmissions.Where(s => s.Grading != null).Sum(s => s.Grading!.Score), 2);

                users.TryGetValue(studentId, out var student);

                studentProgressList.Add(new StudentProgressResponse
                {
                    StudentId = studentId,
                    StudentCode = student?.Code ?? "N/A",
                    StudentName = student?.Name ?? "N/A",
                    ProblemSolved = problemCount == 0 ? 0 : problemSolved,
                    TotalProblem = problemCount,
                    TotalScore = problemCount == 0 ? 0 : totalScore,
                    Progress = problemCount > 0 ? Math.Round((double)problemSolved / problemCount * 100, 2) : 0
                });
            }

            return studentProgressList;
        }

        public async Task<int> GetTotalClassroomsAsync()
        {
            return await (await Repository.GetAllAsync()).CountAsync();
        }
    }
}
