using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Clients;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Grading;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Submission;
using Core.ViewModels.Responses.TestCase;
using Domain.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Services
{
    public partial class SubmissionService : ServiceBase<Submission, SubmissionRequest, SubmissionResponse, GetAllSubmissionRequest>, ISubmissionService
    {
        private readonly HttpClient _gradeSQLClient;
        private readonly HttpClient _gradeSubmissionHttpClient;
        private readonly ITestCaseService _testCaseService;
        private readonly IGradingService _gradingService;
        private readonly IHubContext<ContestHub> _hubContext;
        private readonly IRepository<SubmissionHistory> _submissionHistoryRepository;
        private readonly IRepository<Grading> _gradingRepository;
        private readonly IRepository<Problem> _problemRepository;

        public SubmissionService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            ICampscholarClientFactory campscholarClientFactory,
            ITestCaseService testCaseService,
            IGradingService gradingService,
            IHubContext<ContestHub> hubContext) : base(coreProvider, unitOfWork)
        {
            _gradeSubmissionHttpClient = campscholarClientFactory.CreateHttpClient(InternalClient.GradeSubmission);
            _gradeSQLClient = campscholarClientFactory.CreateHttpClient(InternalClient.GradeSQLSubmission);
            _testCaseService = testCaseService;
            _gradingService = gradingService;
            _hubContext = hubContext;
            _submissionHistoryRepository = UnitOfWork.GetRepositoryByEntityType<SubmissionHistory>();
            _gradingRepository = UnitOfWork.GetRepositoryByEntityType<Grading>();
            _problemRepository = UnitOfWork.GetRepositoryByEntityType<Problem>();
        }

        public async Task<SubmissionResponse> CreateOrUpdateSubmissionAsync(SubmissionRequest request)
        {
            var submission = await (await Repository.GetAllAsync())
                    .FirstOrDefaultAsync(s => s.UserId == request.UserId && s.ProblemId == request.ProblemId);
            var currentUserId = IdentityProvider.Identity.UserId;

            if (submission is null)
            {
                submission = Mapper.Map<Submission>(request);
                submission.SubmissionCount = 1;
                submission.CreatedBy = currentUserId;
                submission.UserId = currentUserId;
                submission.UpdatedBy = currentUserId;
                await Repository.AddAsync(submission);
            }
            else
            {
                if (submission.CreatedBy != currentUserId)
                    throw new DomainException(message: "Don't have authorization", errorCode: ErrorCode.UnAuthorized);

                request.Id = submission.Id; // To ensure submissionId is not modified 

                Mapper.Map(request, submission);

                if (submission.SubmissionCount < 20)
                {
                    submission.SubmissionCount++;
                }

                await Repository.UpdateAsync(submission);
            }

            await UnitOfWork.SaveChangesAsync();

            return Mapper.Map<SubmissionResponse>(submission);
        }

        public async Task<SubmissionResponse?> GetCurrentSubmissionAsync(Guid userId, Guid problemId)
        {
            var submission = await (await Repository.GetAllAsync())
                                .Include(s => s.Grading)
                                .FirstOrDefaultAsync(s => s.UserId == userId && s.ProblemId == problemId);
            var response = Mapper.Map<SubmissionResponse>(submission);
            return response;
        }

        public async Task<ExecuteSubmissionResponse> RunPublicTestCasesSubmissionAsync(RunSubmissionRequest request)
        {
            var testCases = await _testCaseService.GetPublicTestCasesByProblemAsync(request.ProblemId);

            var executeSubmissionTestCases = testCases.Select(t => new ExecuteSubmissionTestCase
            {
                TestCaseId = t.Id.ToString(),
                Input = t.InputData!,
                ExpectedOutput = t.ExpectedOutput!,
            });

            var executeSubmissionRequest = new ExecuteSubmissionRequest
            {
                Code = request.SubmissionCode,
                TestCases = executeSubmissionTestCases.ToList(),
                Language = request.Language,
            };

            return await ExecuteSubmission(executeSubmissionRequest);
        }

        public async Task<StudentSubmissionDetailResponse?> GetStudentSubmissionAsync(Guid userId, Guid problemId)
        {
            var submission = await (await Repository.GetAllAsync())
                .Where(s => (s.Problem is ProblemInClassroom))
                .Include(s => s.Grading)
                .Include(s => s.User)
                .Include(s => s.Problem)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.ProblemId == problemId);

            var latestSubmissionHistory = await _submissionHistoryRepository
                .Where(sh => sh.ProblemId == problemId && sh.UserId == userId)
                .OrderByDescending(sh => sh.CreatedDate)
                .FirstOrDefaultAsync();

            if (submission == null || latestSubmissionHistory == null) return null;

            object? gradingResult;

            if (submission.Problem!.Type == ProblemType.SQL)
            {
                gradingResult = JsonSerializer.Deserialize<GradingSQLAfterExecuteResponse>(latestSubmissionHistory.GradingResult!);
            }
            else
            {
                gradingResult = JsonSerializer.Deserialize<GradingAfterExecuteResponse>(latestSubmissionHistory.GradingResult!);
            }

            if (gradingResult == null) return null;

            double totalExecutionTime = 0;
            double totalMemoryUsageInMB = 0;
            bool isPassed = false;
            int submissionCount = 0;
            List<TestCaseResultResponse> testCaseResults = new();

            var testCases = await _testCaseService.GetTestCasesByProblemAsync(problemId) ?? new List<TestCaseResponse>();
            if (gradingResult is GradingSQLAfterExecuteResponse gradingSQLResult)
            {
                testCaseResults = [
                         new TestCaseResultResponse
                        {
                            TestCaseId = string.Empty,
                            Input = string.Empty,
                            ExpectedOutput = string.Empty,
                            UserOutput = string.Empty,
                            IsPassed = gradingSQLResult.Correct ?? false,
                        }
                    ];
                totalExecutionTime = gradingSQLResult.Runtime;
                totalMemoryUsageInMB = gradingSQLResult.TotalMemoryUsageInMB;
                isPassed = gradingSQLResult.Correct ?? false;
                submissionCount = gradingSQLResult.SubmissionCount;
            }
            else if (gradingResult is GradingAfterExecuteResponse gradingProgrammingResult)
            {
                var testCaseDict = testCases.ToDictionary(tc => tc.Id.ToString(), tc => tc);

                testCaseResults = gradingProgrammingResult.GradingResultList
                    .Where(er => testCaseDict.ContainsKey(er.TestCaseId))
                    .Select(er => new TestCaseResultResponse
                    {
                        TestCaseId = er.TestCaseId,
                        Input = testCaseDict.TryGetValue(er.TestCaseId, out var testCase) ? testCase.InputData ?? "N/A" : "Unknown",
                        ExpectedOutput = testCaseDict.TryGetValue(er.TestCaseId, out testCase) ? testCase.ExpectedOutput ?? "N/A" : "Unknown",
                        UserOutput = er.UserOutput,
                        IsPassed = er.IsPassed,
                    }).ToList();
                totalExecutionTime = gradingProgrammingResult.Runtime;
                totalMemoryUsageInMB = gradingProgrammingResult.TotalMemoryUsageInMB;
                isPassed = gradingProgrammingResult.TotalPassedTestCases == gradingProgrammingResult.TotalTestCases;
                submissionCount = gradingProgrammingResult.SubmissionCount;
            }

            return new StudentSubmissionDetailResponse
            {
                StudentId = userId,
                StudentCode = submission.User?.Code ?? "N/A",
                StudentName = submission.User?.Name ?? "N/A",
                ProblemName = submission.Problem?.Name ?? "N/A",
                ProblemScore = submission.Problem?.Point ?? 0,
                SubmissionId = submission.Id,
                SubmissionCode = submission.SubmissionCode!,
                Language = submission.Language,
                TestCaseResults = testCaseResults,
                SubmissionCount = submissionCount,
                TotalExecutionTime = totalExecutionTime,
                TotalMemoryUsageInMB = totalMemoryUsageInMB,
                IsPassed = isPassed,
            };
        }

        public async Task<ScoreFeedbackResponse> GetScoreAndFeedbackAsync(Guid submissionId)
        {
            var submission = await (await Repository.GetAllAsync())
                .Include(s => s.Grading)
                .FirstOrDefaultAsync(s => s.Id == submissionId);

            if (submission == null)
                throw new DomainException("Submission not found", ErrorCode.NotFound);

            return new ScoreFeedbackResponse
            {
                SubmissionId = submission.Id,
                Score = submission.Grading?.Score ?? 0,
                Feedback = submission.Feedback ?? "No feedback yet"
            };
        }

        public async Task UpdateScoreAsync(Guid submissionId, double newScore)
        {
            var submission = await (await Repository.GetAllAsync())
                .Include(s => s.Grading)
                .FirstOrDefaultAsync(s => s.Id == submissionId);

            if (submission == null)
                throw new DomainException("Submission not found", ErrorCode.NotFound);

            if (submission.Grading == null)
                throw new DomainException("Grading not found for this submission", ErrorCode.BadRequest);

            var grading = await _gradingService.GetByIdAsync(submission.Grading.Id);
            grading!.Score = newScore;

            await _gradingRepository.UpdateAsync(grading);
            await UnitOfWork.SaveChangesAsync();
        }

        public async Task UpdateFeedbackAsync(Guid submissionId, string feedback)
        {
            var submission = await (await Repository.GetAllAsync())
                .Include(s => s.Grading)
                .FirstOrDefaultAsync(s => s.Id == submissionId);

            if (submission == null)
                throw new DomainException("Submission not found", ErrorCode.NotFound);

            submission.Feedback = feedback;

            var latestSubmissionHistory = await _submissionHistoryRepository
                                                .Where(sh => sh.ProblemId == submission.ProblemId && sh.UserId == submission.UserId)
                                                .OrderByDescending(sh => sh.CreatedDate)
                                                .FirstAsync();
            latestSubmissionHistory.Feedback = feedback;

            await Repository.UpdateAsync(submission);
            await _submissionHistoryRepository.UpdateAsync(latestSubmissionHistory);
            await UnitOfWork.SaveChangesAsync();
        }

        public async Task<ExecuteSubmissionResponse> RunAllTestCasesSubmissionAsync(RunSubmissionRequest request)
        {
            var testCases = await _testCaseService.GetTestCasesByProblemAsync(request.ProblemId);

            var executeSubmissionTestCases = testCases.Select(t => new ExecuteSubmissionTestCase
            {
                TestCaseId = t.Id.ToString(),
                Input = t.InputData!,
                ExpectedOutput = t.ExpectedOutput!,
            });

            var executeSubmissionRequest = new ExecuteSubmissionRequest
            {
                Code = request.SubmissionCode!,
                TestCases = executeSubmissionTestCases.ToList(),
                Language = request.Language,
            };

            return await ExecuteSubmission(executeSubmissionRequest);
        }

        private async Task<ExecuteSubmissionResponse> ExecuteSubmission(ExecuteSubmissionRequest request)
        {
            var requestJson = JsonSerializer.Serialize(request,
                new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                });
            var requestStringContent = new StringContent(requestJson, UnicodeEncoding.UTF8, "application/json");
            var response = await _gradeSubmissionHttpClient.PostAsync("/evaluate-code/", requestStringContent);

            var responseString = await response.Content.ReadAsStringAsync();

            var executeSubmissionResponse = JsonSerializer.Deserialize<ExecuteSubmissionResponse>(responseString)!;
            return executeSubmissionResponse;
        }

        public async Task<GradingAfterExecuteResponse> GradeSubmissionAsync(ExecuteSubmissionResponse executeResponse, Guid submissionId, int submissionCount)
        {
            double maxScore = 0;

            var problem = (await (await Repository.GetAllAsync())
                .Include(s => s.Problem)
                .FirstAsync(s => s.Id == submissionId)).Problem!;

            if (problem is ProblemInClassroom problemInClassroom) maxScore = problemInClassroom.Point!.Value;
            else if (problem is ProblemInContest problemInContest) maxScore = problemInContest.Point!.Value;

            var totalTestCases = executeResponse.ExecuteResultList!.Count;
            var testCaseWeight = maxScore / (double)totalTestCases;
            var passedTestCaseNumber = executeResponse.ExecuteResultList.Count(tr => tr.IsPassed);

            var resultPerStudent = new SubmissionResultPerStudent
            {
                PassedTestCasesNumber = passedTestCaseNumber,
                TotalExecuteTime = executeResponse.ExecuteResultList.Sum(tr => tr.ExecutionTime),
                TotalMemoryUsageInMB = executeResponse.ExecuteResultList.Sum(tr => tr.MemoryUsageInMB),
                SubmissionCount = submissionCount
            };

            var finalScore = resultPerStudent.PassedTestCasesNumber * testCaseWeight;
            var addGradingRequest = new GradingRequest
            {
                SubmissionId = submissionId,
                GradingMethod = GradingMethod.Automatically,
                IsPassed = passedTestCaseNumber == totalTestCases ? true : false,
                Runtime = resultPerStudent.TotalExecuteTime,
                Score = finalScore
            };

            var gradingResponse = await _gradingService.CreateOrUpdateGradingAsync(addGradingRequest);

            var finalResponse = new GradingAfterExecuteResponse
            {
                GradingResultList = executeResponse.ExecuteResultList
                                            .Select(er => new GradingResultPerTestCase
                                            {
                                                TestCaseId = er.TestCaseId,
                                                IsPassed = er.IsPassed,
                                                UserOutput = er.UserOutput
                                            }).ToList(),
                TotalMemoryUsageInMB = resultPerStudent.TotalMemoryUsageInMB,
                TotalTestCases = totalTestCases,
                TotalPassedTestCases = passedTestCaseNumber,
                SubmissionCount = resultPerStudent.SubmissionCount
            };
            Mapper.Map(gradingResponse, finalResponse);

            // send signal for updating leaderboard if problem in contest
            if (problem is ProblemInContest contestProblem)
            {
                var contestId = contestProblem.ContestId;
                await _hubContext.Clients.Group(contestId.ToString()).SendAsync("OnUpdateLeaderboard");
            }

            return finalResponse;
        }

        private class ExecuteSubmissionRequest
        {
            [JsonPropertyName("test_cases")]
            public required List<ExecuteSubmissionTestCase> TestCases { get; set; }

            [JsonPropertyName("code")]
            public required string Code { get; set; }

            [JsonPropertyName("language")]
            [JsonConverter(typeof(JsonStringEnumConverter))]
            public required Language Language { get; set; }
        }

        private class ExecuteSubmissionTestCase
        {
            [JsonPropertyName("id")]
            public required string TestCaseId { get; set; }

            [JsonPropertyName("input")]
            public required string Input { get; set; }

            [JsonPropertyName("expected_output")]
            public required string ExpectedOutput { get; set; }
        }

        private class SubmissionResultPerStudent
        {
            public int PassedTestCasesNumber { get; set; }
            public double TotalExecuteTime { get; set; }
            public double TotalMemoryUsageInMB { get; set; }
            public int SubmissionCount { get; set; }
        }
    }
}