using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Classroom;
using Core.ViewModels.Responses.Classroom;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Http;

namespace Core.Services
{
    public interface IClassroomService : IServiceBase<Classroom, ClassroomRequest, ClassroomResponse, GetAllClassroomRequest>
    {
        Task<Guid> CreateOrUpdateAsync(ClassroomRequest request);
        Task<bool> DeActiveClassroomAsync(Guid id);
        public Task<bool> CheckNoDuplicateClassAsync(string newClassName);
        public Task<bool> ImportStudentsAsync(Guid classroomId, IFormFile studentListFile);
        public Task<bool> RemoveStudentsAsync(Guid classroomId, Guid studentId);
        public Task<List<StudentResponse>> GetStudentsByClassAsync(Guid classId);
        public Task<List<ClassroomPreviewResponse>> GetAllClassroomPreviewsByInstructorAsync(Guid instructorId);
        public Task<List<ClassroomPreviewResponse>> GetAllClassroomPreviewsByStudentAsync(Guid studentId);
        public Task<ClassroomWithTopicsResponse?> GetClassroomWithTopicsByIdAsync(Guid id);
        public Task<ClassroomWithStudentsPerfomanceResponse?> GetClassroomWithStudentsPerfomanceByIdAsync(Guid id);
        public Task<List<TopicProgressResponse>> GetTopicProgressByClassroomAsync(Guid classroomId);
        public Task<List<ClassroomLeaderboardResponse>> GetClassroomLeaderboardAsync(Guid classroomId);
        public Task<List<StudentTopicListResponse>> GetStudentTopicListAsync(Guid classroomId, Guid studentId);
        public Task<StudentTopicProgressResponse> GetStudentProgressByClassroomAsync(Guid classroomId, Guid studentId);
        public Task<byte[]> GetClassroomScoresAsync(Guid classroomId, string className);
        public Task<int> GetTotalClassroomsAsync();

    }
}
