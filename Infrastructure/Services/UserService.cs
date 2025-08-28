using AutoMapper;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Storage;
using Core.Caching;
using Core.Constants;
using Core.Entities;
using Core.IdentityServer.Constants.Authorization;
using Core.Services;
using Core.Storage;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses;
using Core.ViewModels.Responses.User;
using Domain.Commons;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Security.Claims;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly IExternalStorageService _storageService;
        private readonly string _avatarsContainerName;
        private readonly IUserActivityLogger _userActivityLogger;
        private readonly IUnitOfWork _unitOfWork;
        public UserService(UserManager<User> userManager,
            IMapper mapper,
            IOptions<StorageConfig> storageConfigOptions,
            IStorageService<IExternalStorageService> storageServiceInterface,
            IUserActivityLogger activityLogger, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _mapper = mapper;
            _storageService = storageServiceInterface.Service;
            _avatarsContainerName = storageConfigOptions.Value.Container.Avatars;
            _userActivityLogger = activityLogger;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<User>> GetFilteredUsers(Func<User, bool> predicate)
        {
            return (await _userManager.Users.ToListAsync()).Where(predicate).ToList();
        }

        public async Task<UserResponse?> GetUserByIdAsync(Guid id)
        {
            var userResponse = await _userManager.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => _mapper.Map<UserResponse>(u))
                .FirstOrDefaultAsync();

            if (userResponse == null)
                throw new DomainException(message: $"User with ID {id} does not exist.", errorCode: "ERROR", httpCode: 400);

            return userResponse;
        }

        public async Task<UserProfileResponse> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new DomainException(message: "User not found.", errorCode: ErrorCode.ServerError, httpCode: 404);

            if (request.Avatar is not null)
            {
                var avatarFileName = $"{userId}{Path.GetExtension(request.Avatar!.FileName)}";

                // remove old avatar and post avatar file on minio
                if (!string.IsNullOrEmpty(user.AvatarUrl))
                {
                    await _storageService.RemoveFileIfExistedAsync(_avatarsContainerName, user.AvatarUrl);
                }
                using (var ms = new MemoryStream())
                {
                    await request.Avatar.CopyToAsync(ms);
                    await _storageService.UploadBytesAsync(avatarFileName, _avatarsContainerName, ms.ToArray());
                }

                user.AvatarUrl = avatarFileName;

                // update AVATAR_URL claim values
                await UpdateClaims(user, "AVATAR_URL", user.AvatarUrl);
            }

            if (request.Bio is not null)
            {
                user.Bio = request.Bio;
            }

            await _userManager.UpdateAsync(user);

            return new UserProfileResponse
            {
                AvatarFileName = user.AvatarUrl ?? string.Empty,
                Bio = user.Bio ?? string.Empty
            };
        }

        private async Task UpdateClaims(User user, string claimType, string newValue)
        {
            var existingClaim = (await _userManager.GetClaimsAsync(user))
                .FirstOrDefault(c => c.Type == claimType);
            if (existingClaim != null)
            {
                await _userManager.RemoveClaimAsync(user, existingClaim);
            }

            var newClaim = new Claim(claimType, newValue);
            await _userManager.AddClaimAsync(user, newClaim);
        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _userManager.Users.CountAsync();
        }
        public async Task<List<DailyCount>> GetDailyActiveUsersAsync(DateTime from, DateTime to)
        {
            var result = new List<DailyCount>();

            for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                var activeUsers = await _userActivityLogger.GetActiveUsersAsync(date);
                result.Add(new DailyCount { Date = date, Count = activeUsers.Count });
            }

            return result;
        }

        public async Task<List<TopInstructorResponse>> GetTopInstructorsAsync(DateTime from, DateTime to)
        {
            var problems = await _unitOfWork.GetRepositoryByEntityType<Problem>()
                .Where(p => p.CreatedDate >= from && p.CreatedDate <= to && !p.IsDeleted)
                .GroupBy(p => p.CreatedBy)
                .Select(g => new { UserId = g.Key, ProblemCount = g.Count() })
                .ToListAsync();

            var contests = await _unitOfWork.GetRepositoryByEntityType<Contest>()
                .Where(c => c.CreatedDate >= from && c.CreatedDate <= to && !c.IsDeleted)
                .GroupBy(c => c.CreatedBy)
                .Select(g => new { UserId = g.Key, ContestCount = g.Count() })
                .ToListAsync();

            var classes = await _unitOfWork.GetRepositoryByEntityType<Classroom>()
                .Where(c => c.CreatedDate >= from && c.CreatedDate <= to && !c.IsDeleted)
                .GroupBy(c => c.CreatedBy)
                .Select(g => new { UserId = g.Key, ClassCount = g.Count() })
                .ToListAsync();

            var allUserIds = problems.Select(x => x.UserId)
                .Union(contests.Select(x => x.UserId))
                .Union(classes.Select(x => x.UserId))
                .Distinct()
                .ToList();

            var usersInDb = await _userManager.Users
                .Where(u => allUserIds.Contains(u.Id) && !u.IsDeleted)
                .ToListAsync();

            var problemDict = problems.ToDictionary(p => p.UserId, p => p.ProblemCount);
            var contestDict = contests.ToDictionary(c => c.UserId, c => c.ContestCount);
            var classDict = classes.ToDictionary(cl => cl.UserId, cl => cl.ClassCount);

            var result = usersInDb
                .Select(u => new TopInstructorResponse
                {
                    Id = u.Id,
                    Name = u.Name + " - " + u.Code,
                    ProblemsCreated = problemDict.TryGetValue(u.Id, out var pc) ? pc : 0,
                    ContestsOrganized = contestDict.TryGetValue(u.Id, out var cc) ? cc : 0,
                    ClassesManaged = classDict.TryGetValue(u.Id, out var clc) ? clc : 0
                })
                .OrderByDescending(u => u.ProblemsCreated + u.ContestsOrganized + u.ClassesManaged)
                .Take(5)
                .ToList();

            return result;
        }

        public async Task<List<User>> GetUsersByClaimAsync(string claimType, string claimValue)
        {
            var claim = new Claim(claimType, claimValue);

            return await _userManager.GetUsersForClaimAsync(claim) as List<User>
                ?? new List<User>();
        }
    }
}
