using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Requests.TestCase;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.TestCase;

namespace Core.Services
{
    public interface ITestCaseService : IServiceBase<TestCase, TestCaseRequest, TestCaseResponse, GetAllTestCaseRequest>
    {
        public Task<TestCaseResponse> CreateOrUpdateTestCaseAsync(TestCaseRequest request);
        public Task<List<TestCaseResponse>> GetPublicTestCasesByProblemAsync(Guid problemId);
        public Task<List<TestCaseResponse>> GetTestCasesByProblemAsync(Guid problemId);
        public Task<bool> DeActiveTestCaseAsync(Guid id);
        Task<MainGenerateResponse> GenerateMainResourceAsync(string problemId, string? problemDescription);
        Task<SpecGenerateResponse> GenerateTestCaseSpecAsync(
            string problemId,
            string? problemDescription,
            string? mainSolution,
            int? numberOfTestcase,
            List<SampleTestCase>? existingTestcasesJson);
    }
}
