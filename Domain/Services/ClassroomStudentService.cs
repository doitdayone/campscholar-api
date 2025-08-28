using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using Core.Entities;
using Core.Services;

namespace Domain.Services
{
    public class ClassroomStudentService : IClassroomStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly IRepository<ClassroomStudent> _repository;

        public ClassroomStudentService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _repository = unitOfWork.GetRepositoryByEntityType<ClassroomStudent>();
        }

        public async Task<bool> ImportStudentsToClassByEmailAsync(Guid classroomId, List<string> studentEmails, Guid importerId)
        {
            var studentIds = (await _userService.GetFilteredUsers(s => studentEmails.Exists(e => e.Equals(s.Email, StringComparison.OrdinalIgnoreCase))))
                                            .Select(s => s.Id);

            var classroomStudents = studentIds.Select(si => new ClassroomStudent
            {
                ClassroomId = classroomId,
                StudentId = si,
                CreatedBy = importerId,
                UpdatedBy = importerId
            });

            await _repository.BulkAddAsync(classroomStudents);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveStudentFromClassroomAsync(Guid classroomId, Guid studentId)
        {
            var classroomStudent = _repository.Where(cs => cs.ClassroomId == classroomId && cs.StudentId == studentId).FirstOrDefault();

            if (classroomStudent is not null)
            {
                await _repository.HardDeleteAsync(classroomStudent);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
