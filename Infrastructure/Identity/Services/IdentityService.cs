using AutoMapper;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Extension;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Extensions;
using CleanBase.Core.Filter;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Email.Enums;
using Core.Email.Interfaces;
using Core.Entities;
using Core.Enums;
using Core.Helpers;
using Core.Identity.Interfaces;
using Core.IdentityServer.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Identity;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Identity;
using Core.ViewModels.Responses.User;
using Domain.Extensions.Identity;
using Domain.Extensions.Linq;
using IdentityModel;
using Infrastructure.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Identity.Services
{
    public sealed class IdentityService : IIdentityService
    {
        private readonly ISmartLogger _logger;
        private readonly UserManager<User> _userManager;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly JwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;
        private readonly IExcelService _excelService;
        private readonly IFilterFactory _filterFactory;
        private readonly IMapper _mapper;

        public IdentityService(
            ISmartLogger logger,
            UserManager<User> userManager,
            IPasswordHasher<User> passwordHasher,
            JwtService jwtService,
            IEmailService emailService,
            AppDbContext appDbContext,
            IExcelService excelService,
            IFilterFactory filterFactory,
            IMapper mapper
        )
        {
            _logger = logger;
            _userManager = userManager;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _emailService = emailService;
            _context = appDbContext;
            _excelService = excelService;
            _filterFactory = filterFactory;
            _mapper = mapper;
        }

        public async Task<User?> FindUserAsync(FindUserRequest request)
        {
            try
            {
                var result = await _userManager.Users
                    .FirstAsync(u => u.Code.ToLower() == request.Code.ToLower())
                    .ConfigureAwait(false);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(FindUserAsync));
                return null;
            }
        }

        public async Task<object> CreateUserAsync(CreateUserRequest request)
        {
            try
            {
                var searchResult = await FindUserAsync(new(request.Code));

                if (searchResult is not null)
                    throw new DomainException($"User with code '{request.Code}' already exists.", errorCode: ErrorCode.BadRequest);

                var user = request.ToEntity();
                var randomPassword = string.IsNullOrWhiteSpace(request.InitialPassword)
                                            ? Randomize.RandomString(10)
                                            : request.InitialPassword;
                user.PasswordHash = _passwordHasher.HashPassword(user, randomPassword);
                user.InitialPassword = randomPassword;

                var result = await _userManager.CreateAsync(user).ConfigureAwait(false);


                if (!result.Succeeded)
                {
                    var errorList = result.Errors.Select(error => new ErrorCodeDetail
                    {
                        Code = error.Code,
                        Message = error.Description
                    }).ToList();

                    throw new DomainException("Failed to create user.", errorCode: ErrorCode.ServerError);
                }
                var claims = user.SelectClaims();
                claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Read));
                claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Delete));

                await _userManager.AddClaimsAsync(user, claims).ConfigureAwait(false);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(CreateUserAsync));
                throw;
            }
        }

        public async Task<object> CreateUsersFromExcelFileAsync(IFormFile file)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var results = new List<CreateUserRequest>();

                var users = await _excelService.GetUsersFromExcelFileAsync(file).ConfigureAwait(false);

                foreach (var u in users)
                {
                    var searchResult = await FindUserAsync(new FindUserRequest(u.Code));

                    if (searchResult is not null)
                        throw new DomainException($"User with code '{u.Code}' already exists.", errorCode: ErrorCode.BadRequest);

                    var user = u.ToEntity();
                    var randomPassword = Randomize.RandomString(10);
                    user.PasswordHash = _passwordHasher.HashPassword(user, randomPassword);
                    user.InitialPassword = randomPassword;

                    var result = await _userManager.CreateAsync(user).ConfigureAwait(false);

                    if (!result.Succeeded)
                    {
                        var errorList = result.Errors.Select(error => new ErrorCodeDetail
                        {
                            Code = error.Code,
                            Message = error.Description
                        }).ToList();

                        throw new DomainException("Failed to create user.", errorCode: ErrorCode.ServerError);
                    }

                    var claims = user.SelectClaims();

                    if (u.Role == UserRole.Instructor)
                    {
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.InstructorRead));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.InstructorWrite));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.InstructorUpdate));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.InstructorDelete));
                    }
                    else if (u.Role == UserRole.Supporter)
                    {
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.SupporterRead));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.SupporterWrite));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.SupporterUpdate));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.SupporterDelete));
                    }
                    else
                    {
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Read));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Write));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Update));
                        claims.Add(new Claim(JwtClaimTypes.Scope, ApiScope.Delete));
                    }

                    await _userManager.AddClaimsAsync(user, claims).ConfigureAwait(false);

                    results.Add(new CreateUserRequest(u.Name, u.Code, u.Email, u.Role, randomPassword));
                }

                var fileBytes = _excelService.CreateExcelFileWithPassword(results);
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileResult = new FileContentResult(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = $"AccountListGenerated_{timestamp}.xlsx"
                };

                await transaction.CommitAsync();
                return fileResult;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.Error(ex, ex.Message, nameof(CreateUsersFromExcelFileAsync));
                throw;
            }
        }

        public async Task<bool> GenerateEmailVerificationTokenAsync(string email)
        {
            try
            {
                var searchResult = await _userManager.FindByEmailAsync(email);

                if (searchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);


                var token = await _userManager
                .GenerateEmailConfirmationTokenAsync(searchResult)
                .ConfigureAwait(false);

                var stringToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(token));

                var parameters = _emailService.GenerateEmailConfirmationParameters(searchResult, stringToken);

                await _emailService.SendAsync(EmailType.Verification, email, parameters);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(FindUserAsync));
                throw;
            }
        }

        public async Task<object> VerifyEmailAsync(VerifyEmailRequest request)
        {
            try
            {
                var searchResult = await FindUserAsync(new(request.Email));

                if (searchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var token = Encoding.UTF8.GetString(Convert.FromBase64String(request.Token));

                var result = await _userManager
                    .ConfirmEmailAsync(searchResult, token)
                    .ConfigureAwait(false);

                if (!result.Succeeded)
                    throw new DomainException("Cannot comfirm email.", errorCode: ErrorCode.ServerError);

                var claimsResult = await _userManager
                    .AddClaimsAsync(searchResult, searchResult.SelectClaims())
                    .ConfigureAwait(false);

                if (!claimsResult.Succeeded)
                    throw new DomainException("Cannot comfirm email. ", errorCode: ErrorCode.ServerError);

                var tokens = GenerateTokensAsync(searchResult);
                return tokens;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(VerifyEmailAsync));
                throw;
            }
        }

        public async Task<bool> GenerateResetPasswordTokenAsync(string email)
        {
            try
            {
                var searchResult = await _userManager.FindByEmailAsync(email);

                if (searchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(searchResult)
                    .ConfigureAwait(false);

                var stringToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(token));

                var parameters = _emailService.GenerateResetPasswordParameters(searchResult, stringToken);

                await _emailService.SendAsync(EmailType.ResetPassword, email, parameters);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(GenerateResetPasswordTokenAsync));
                throw;
            }
        }

        public async Task<object> ResetPasswordAsync(ResetPasswordRequest request)
        {
            try
            {
                var searchResult = await _userManager.FindByEmailAsync(request.Email);

                if (searchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var token = Encoding.UTF8.GetString(Convert.FromBase64String(request.Token));

                var result = await _userManager
                    .ResetPasswordAsync(searchResult, token, request.Password)
                    .ConfigureAwait(false);

                if (!result.Succeeded)
                    throw new DomainException("Cannot reset password", errorCode: ErrorCode.ServerError);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(ResetPasswordAsync));
                throw;
            }
        }

        public async Task<object> ChangePasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                var searchResult = await FindUserAsync(new(request.Email));
                if (searchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var isOldPasswordCorrect = await _userManager
                    .CheckPasswordAsync(searchResult, request.OldPassword)
                    .ConfigureAwait(false);

                if (!isOldPasswordCorrect)
                    throw new DomainException("Wrong old password", errorCode: ErrorCode.BadRequest);

                var user = searchResult;
                user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);

                var result = await _userManager.UpdateAsync(user).ConfigureAwait(false);
                if (!result.Succeeded)
                    throw new DomainException("Cannot update", errorCode: ErrorCode.ServerError);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(ChangePasswordAsync));
                throw;
            }
        }

        public async Task<object> DeleteUserAsync(FindUserRequest request)
        {
            try
            {
                var userSearchResult = await FindUserAsync(new(request.Code));

                if (userSearchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var user = userSearchResult;
                var result = await _userManager.DeleteAsync(user).ConfigureAwait(false);
                if (!result.Succeeded)
                    throw new DomainException("Cannot delete", errorCode: ErrorCode.ServerError);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(DeleteUserAsync));
                throw;
            }
        }


        public async Task<(string accessToken, string refreshToken)> GenerateTokensAsync(User user)
        {
            try
            {
                var claims = await _userManager.GetClaimsAsync(user);

                var accessToken = _jwtService.GenerateJwtToken(user, claims);

                var refreshToken = _jwtService.GenerateRefreshToken();


                return (accessToken, refreshToken);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(GenerateTokensAsync));
                throw;
            }
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var searchResult = await _userManager.FindByEmailAsync(request.Email);

            if (searchResult == null)
                throw new DomainException("Account is not exist", errorCode: ErrorCode.BadRequest);

            var isRightPassword = await _userManager
                .CheckPasswordAsync(searchResult, request.Password)
                .ConfigureAwait(false);

            if (!isRightPassword)
                throw new DomainException("Wrong password", errorCode: ErrorCode.BadRequest);

            var tokens = await GenerateTokensAsync(searchResult);

            return new LoginResponse
            {
                AccessToken = tokens.accessToken,
                RefreshToken = tokens.refreshToken,
            };
        }

        private Expression<Func<User, bool>> GetFilterExpressionForUsers(GetAllAccountRequest request)
        {
            Expression<Func<User, bool>>? query = null;

            var filters = request.AccountFilter.BuildFiltersSafely(_filterFactory);

            foreach (var f in filters)
            {
                var expr = f.BuildExpression<User>();
                query = query == null ? expr : query.AndAlso(expr);
            }

            return query ?? (x => true);
        }

        public async Task<ListResult<AccountResponse>> GetUsersAsync(GetAllAccountRequest request)
        {
            var predicate = GetFilterExpressionForUsers(request);
            var query = _userManager.Users.Where(predicate);

            var total = await query.CountAsync();
            var skip = request.Skip ?? (request.PageIndex ?? 0) * (request.PageSize > 0 ? request.PageSize : 20);

            if (!string.IsNullOrEmpty(request.SortField) && request.Asc.HasValue)
            {
                query = query.OrderDynamic(request.SortField, request.Asc.Value);
            }

            var users = await query
                .Skip(skip)
                .Take(request.PageSize > 0 ? request.PageSize : 20)
                .ToListAsync();

            var responses = new List<AccountResponse>();

            foreach (var user in users)
            {
                var response = _mapper.Map<AccountResponse>(user);

                var role = await GetUserRoleAsync(user);
                if (role == "Admin")
                {
                    continue;
                }
                response.Role = await GetUserRoleAsync(user);
                responses.Add(response);
            }

            return new ListResult<AccountResponse>(responses, total)
            {
                Skiped = skip,
                PageSize = request.PageSize,
            };
        }

        private async Task<string?> GetUserRoleAsync(User user)
        {
            var claims = await _userManager.GetClaimsAsync(user);
            var scopes = claims
                .Where(c => c.Type == JwtClaimTypes.Scope)
                .Select(c => c.Value)
                .ToList();

            if (scopes.Contains(ApiScope.AdminRead)) return "Admin";
            if (scopes.Contains(ApiScope.InstructorRead)) return "Instructor";
            if (scopes.Contains(ApiScope.SupporterRead)) return "Supporter";
            if (scopes.Contains(ApiScope.Read)) return "Student";

            return null;
        }

        public async Task<object> DeActiveUserAsync(FindUserRequest request)
        {
            try
            {
                var userSearchResult = await FindUserAsync(new(request.Code));

                if (userSearchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var user = userSearchResult;

                user.IsDeleted = true;

                var result = await _userManager.UpdateAsync(user).ConfigureAwait(false);
                if (!result.Succeeded)
                    throw new DomainException("Cannot soft delete user", errorCode: ErrorCode.ServerError);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(DeActiveUserAsync));
                throw;
            }
        }

        public async Task<object> RestoreUserAsync(FindUserRequest request)
        {
            try
            {
                var userSearchResult = await FindUserAsync(new(request.Code));

                if (userSearchResult is null)
                    throw new DomainException("User does not exist", errorCode: ErrorCode.BadRequest);

                var user = userSearchResult;

                user.IsDeleted = false;

                var result = await _userManager.UpdateAsync(user).ConfigureAwait(false);
                if (!result.Succeeded)
                    throw new DomainException("Cannot soft delete user", errorCode: ErrorCode.ServerError);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(DeActiveUserAsync));
                throw;
            }
        }
    }
}
