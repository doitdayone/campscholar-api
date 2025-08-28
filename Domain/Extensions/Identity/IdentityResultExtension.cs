using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.ViewModels.Requests.User;
using IdentityModel;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace Domain.Extensions.Identity
{
    public static class IdentityResultExtension
    {
        /// <summary>
        /// Converts a <see cref="CreateUserRequest"/> object to a <see cref="User"/> entity.
        /// </summary>
        /// <param name="dto">The <see cref="CreateUserRequest"/> object to convert.</param>
        /// <returns>A <see cref="User"/> entity.</returns>
        public static User ToEntity(this CreateUserRequest dto) =>
            new User()
            {
                Name = dto.Name,
                Code = dto.Code,
                UserName = dto.Code,
                Email = dto.Email,
                InitialPassword = dto.InitialPassword ?? string.Empty,
            };

        /// <summary>
        /// Selects the identity provider from the authentication result.
        /// </summary>
        /// <param name="result">The <see cref="AuthenticateResult"/> to extract the identity provider from.</param>
        /// <returns>The identity provider as a string.</returns>
        public static string SelectIdentityProvider(this AuthenticateResult result) =>
            result.Properties.Items[".AuthScheme"];

        /// <summary>
        /// Selects claims for the given <paramref name="user"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> whose claims are being selected.</param>
        /// <param name="provider">The identity provider for the claims (optional).</param>
        /// <returns>A list of <see cref="Claim"/> objects.</returns>
        public static List<Claim> SelectClaims(
            this User user,
            string provider = IdentityProvider.Local
        ) =>
            new List<Claim>
            {
                new Claim("PREFERRED_USERNAME", user.Code),
                new Claim("USER_ID", user.Id.ToString()),
                new Claim("AVATAR_URL", user.AvatarUrl ?? ""),
                new Claim(JwtClaimTypes.IdentityProvider, provider),
                new Claim(JwtClaimTypes.Name, user.Name),
                new Claim(JwtClaimTypes.Email, user.Email ?? ""),
                new Claim(JwtClaimTypes.Subject, user.Id.ToString()),
            };
    }
}
