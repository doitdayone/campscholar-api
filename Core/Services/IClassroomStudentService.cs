namespace Core.Services
{
    public interface IClassroomStudentService
    {
        public Task<bool> ImportStudentsToClassByEmailAsync(Guid classroomId, List<string> studentEmails, Guid importerId);
        public Task<bool> RemoveStudentFromClassroomAsync(Guid classroomId, Guid studentId);
    }
}
