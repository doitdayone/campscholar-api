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
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Requests.TestCase;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.TestCase;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace Domain.Services
{
    public class TestCaseService : ServiceBase<TestCase, TestCaseRequest, TestCaseResponse, GetAllTestCaseRequest>, ITestCaseService
    {
        private readonly IRepository<Problem> _problemRepository;
        private readonly HttpClient _genTestCaseClient;

        public TestCaseService(ICoreProvider coreProvider, IUnitOfWork unitOfWork, ICampscholarClientFactory campscholarClientFactory
) : base(coreProvider, unitOfWork)
        {
            _problemRepository = UnitOfWork.GetRepositoryByEntityType<Problem>();
            _genTestCaseClient = campscholarClientFactory.CreateHttpClient(InternalClient.GenerateTestCase);

        }

        public async Task<TestCaseResponse> CreateOrUpdateTestCaseAsync(TestCaseRequest request)
        {
            TestCase testCase;

            if (request.Id == null)
            {
                testCase = Mapper.Map<TestCase>(request);
                await Repository.AddAsync(testCase);
            }
            else
            {
                testCase = await Repository.FindAsync(request.Id);

                if (testCase == null)
                    throw new DomainException(message: "TestCase not found.", errorCode: ErrorCode.NotFound);

                if (testCase.CreatedBy != IdentityProvider.Identity.UserId)
                    throw new DomainException(message: "Don't have authorization", errorCode: ErrorCode.UnAuthorized);

                Mapper.Map(request, testCase);
                await Repository.UpdateAsync(testCase);
            }

            await UnitOfWork.SaveChangesAsync();

            return Mapper.Map<TestCaseResponse>(testCase);
        }

        public async Task<bool> DeActiveTestCaseAsync(Guid id)
        {
            var existingTestCase = await Repository.FindAsync(id);
            if (existingTestCase?.CreatedBy == IdentityProvider.Identity.UserId)
            {
                await Repository.DeleteAsync(existingTestCase);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<TestCaseResponse>> GetPublicTestCasesByProblemAsync(Guid problemId)
        {
            var problem = await _problemRepository.FindAsync(problemId);

            // set problemId is parentId if problem is in classroom or contest
            if (problem.ParentId.HasValue)
            {
                problemId = problem.ParentId.Value;
            }

            var testCases = await (await Repository.GetAllAsync())
                                    .Where(t => t.ProblemId == problemId && t.IsPublic)
                                    .ToListAsync();
            return Mapper.Map<List<TestCaseResponse>>(testCases);
        }

        public async Task<List<TestCaseResponse>> GetTestCasesByProblemAsync(Guid problemId)
        {
            var problem = await _problemRepository.FindAsync(problemId);

            // set problemId is parentId if problem is in classroom or contest
            if (problem.ParentId.HasValue)
            {
                problemId = problem.ParentId.Value;
            }

            var testCases = await (await Repository.GetAllAsync())
                                    .Where(t => t.ProblemId == problemId)
                                    .ToListAsync();
            return Mapper.Map<List<TestCaseResponse>>(testCases);
        }
        public async Task<MainGenerateResponse> GenerateMainResourceAsync(string problemId, string? problemDescription)
        {
            var requestBody = new
            {
                problemId = problemId,
                problemContent = problemDescription
            };

            var response = await _genTestCaseClient.PostAsJsonAsync("/main-generate", requestBody);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<MainGenerateResponse>();
            return result!;
        }

        public async Task<SpecGenerateResponse> GenerateTestCaseSpecAsync(
            string problemId,
            string? problemDescription,
            string? mainSolution,
            int? numberOfTestcase,
            List<SampleTestCase>? existingTestcasesJson)
        {
            var requestBody = new
            {
                problemId = problemId,
                problemContent = problemDescription,
                mainSolution = mainSolution,
                numberOfTestCases = numberOfTestcase,
                existingTestCases = existingTestcasesJson
            };

            var response = await _genTestCaseClient.PostAsJsonAsync("/spec-generate", requestBody);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<SpecGenerateResponse>();
            return result!;
        }

    }
}