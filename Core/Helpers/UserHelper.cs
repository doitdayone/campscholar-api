using Core.Enums;
using System.Security.Claims;

namespace Core.Helpers
{
    public static class UserHelper
    {
        public static bool IsStudentRole(ClaimsPrincipal user)
        {
            var scopeClaims = user.Claims
            .Where(c => c.Type == "scope")
            .Select(c => c.Value.ToLower())
            .ToList();

            return !scopeClaims.Any(c => c.Contains(UserRole.Supporter.ToString().ToLower()) ||
                                    c.Contains(UserRole.Instructor.ToString().ToLower()) ||
                                    c.Contains(UserRole.Admin.ToString().ToLower()));
        }

        public static UserRole GetUserRole(ClaimsPrincipal user)
        {
            var scopeClaims = user.Claims
            .Where(c => c.Type == "scope")
            .Select(c => c.Value.ToLower())
            .ToList();

            if (scopeClaims.Any(c => c.Contains(UserRole.Supporter.ToString().ToLower()))) return UserRole.Supporter;
            if (scopeClaims.Any(c => c.Contains(UserRole.Instructor.ToString().ToLower()))) return UserRole.Instructor;
            if (scopeClaims.Any(c => c.Contains(UserRole.Admin.ToString().ToLower()))) return UserRole.Admin;
            return UserRole.Student;
        }
    }
}
