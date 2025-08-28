using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Classroom;
using Microsoft.AspNetCore.Http;

namespace Core.Services
{
    public interface IExcelService
    {
        Task<List<CreateUserRequest>> GetUsersFromExcelFileAsync(IFormFile file);
        Task<List<string>> GetStudentEmailsFromExcelFileAsync(IFormFile file);
        byte[] CreateExcelFileWithPassword(IEnumerable<CreateUserRequest> userResults);
        byte[] ExportClassroomScores(string className, List<TopicScoreResponse> topicScores);
    }
}
