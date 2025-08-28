using CleanBase.Core.Infrastructure.Jobs;
using CleanBase.Core.Services.Core.Base;
using Core.Caching;
using Core.Clients;
using Core.Email.Interfaces;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Identity.Interfaces;
using Core.IdentityServer.Constants.Authorization;
using Core.Services;
using Core.Storage;
using IdentityModel;
using Infrastructure.Caching.Redis;
using Infrastructure.Clients;
using Infrastructure.Commons;
using Infrastructure.Context;
using Infrastructure.Identity.Services;
using Infrastructure.Jobs;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Minio;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;

namespace Infrastructure
{
    public static class InfrastructureBootstrapper
    {
        public static IServiceCollection RegisterInfrastructureService(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            AddInternalServices(ref services, configuration);
            AddExternalServices(ref services, configuration);
            AddIdentity(ref services, configuration);
            MigrateDatabase(ref services);

            return services;
        }

        private static void AddInternalServices(ref IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppConfig>(configuration.GetSection(nameof(AppConfig)));
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<JwtService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<INotificationService, NotificationService>();

            services.RegisterJobConsumers();
            services.RegisterRepositories();
        }

        private static void AddExternalServices(ref IServiceCollection services, IConfiguration configuration)
        {
            // Add Hangfire
            services.UseHangfireBackgroundJob();

            // Add Redis
            var redisConfig = configuration.GetSection("RedisCacheSettings");
            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfig["ConnectionString"]));
            services.AddScoped<ICacheProvider, RedisCacheProvider>();
            services.AddScoped<IUserActivityLogger, RedisUserActivityLogger>();

            // Add Minio
            services.Configure<MinIOConfig>(
                configuration.GetSection(MinIOConfig.SectionKey)
            );

            var serviceProvider = services.BuildServiceProvider();
            var minIOConfigOptions = serviceProvider.GetRequiredService<IOptions<MinIOConfig>>().Value;

            services.AddMinio(c => c
                .WithEndpoint(minIOConfigOptions.EndPoint)
                .WithCredentials(minIOConfigOptions.AccessKey, minIOConfigOptions.SecretKey)
                .WithSSL(minIOConfigOptions.UseSSL)
                .Build());

            services.AddScoped<IExternalStorageService, MinIOService>();

            // Add Internal Client Config
            services.AddHttpClient();
            services.Configure<InternalClientConfig>(
                configuration.GetSection(InternalClientConfig.SectionKey)
            );
            services.AddScoped<ICampscholarClientFactory, CampscholarClientFactory>();
        }

        private static void MigrateDatabase(ref IServiceCollection services)
        {
            var db = services.BuildServiceProvider().GetRequiredService<AppDbContext>().Database;
            db.Migrate();
        }

        private static void AddIdentity(ref IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var settings = configuration.GetSection(nameof(AppConfig)).Get<AppConfig>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.JwtConfig.SigningKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidAudience = settings.JwtConfig.Audience,
                    ValidateIssuerSigningKey = true,
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userName = context.Principal?.Identity?.Name;
                        var logger = context.HttpContext.RequestServices.GetService<ISmartLogger>();

                        logger.UserName = string.IsNullOrEmpty(userName) ? "anonymous" : userName;

                        var originalPrincipal = context.Principal;
                        var originalClaims = originalPrincipal.Claims.ToList();
                        var newClaims = new List<Claim>(originalClaims);

                        var scopeClaims = originalClaims
                            .Where(c => c.Type.Equals("scope", StringComparison.OrdinalIgnoreCase))
                            .Select(c => c.Value)
                            .ToList();

                        var allScopes = new List<string>();

                        foreach (var scopeValue in scopeClaims)
                        {
                            if (scopeValue.Contains(" "))
                                allScopes.AddRange(scopeValue.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                            else
                                allScopes.Add(scopeValue);
                        }

                        var permissions = new HashSet<string>();
                        var roles = new HashSet<string>();

                        foreach (var scope in allScopes)
                        {
                            permissions.Add(scope);

                            var parts = scope.Split('_', 2);
                            if (parts.Length == 2)
                            {
                                roles.Add(parts[0]);
                            }
                        }

                        newClaims.AddRange(permissions.Select(p => new Claim("PERMISSION", p)));
                        newClaims.AddRange(roles.Select(r => new Claim("ROLE", r)));

                        var identity = new ClaimsIdentity(newClaims, "jwt");
                        var newPrincipal = new ClaimsPrincipal(identity);
                        context.Principal = newPrincipal;

                        var provider = context.HttpContext.RequestServices.GetService<IIdentityProvider>();

                        context.HttpContext.User = context.Principal;
                        await provider.UpdateIdentity(newPrincipal, context.SecurityToken.ToString());
                    }
                };


            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(ApiPolicy.ReadAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Read);
                });

                options.AddPolicy(ApiPolicy.WriteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Write);
                });

                options.AddPolicy(ApiPolicy.UpdateAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Update);
                });

                options.AddPolicy(ApiPolicy.DeleteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Delete);
                });


                options.AddPolicy(ApiPolicy.AdminReadAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.AdminRead, ApiScope.SupporterRead);
                });

                options.AddPolicy(ApiPolicy.AdminWriteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.AdminWrite, ApiScope.SupporterWrite);
                });

                options.AddPolicy(ApiPolicy.AdminUpdateAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.AdminUpdate, ApiScope.SupporterUpdate);
                });

                options.AddPolicy(ApiPolicy.AdminDeleteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.AdminDelete, ApiScope.SupporterDelete);
                });

                options.AddPolicy(ApiPolicy.InstructorReadAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.InstructorRead);
                });

                options.AddPolicy(ApiPolicy.InstructorWriteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.InstructorWrite);
                });

                options.AddPolicy(ApiPolicy.InstructorUpdateAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.InstructorUpdate);
                });

                options.AddPolicy(ApiPolicy.InstructorDeleteAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.InstructorDelete);
                });

                options.AddPolicy(ApiPolicy.UpdateProfilePasswordAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Update);
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.UpdateProfilePassword);
                });

                options.AddPolicy(ApiPolicy.ClassroomReadAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope, ApiScope.Read, ApiScope.InstructorRead);
                });

                options.AddPolicy(ApiPolicy.CommonUserAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope,
                        ApiScope.Read,
                        ApiScope.Write,
                        ApiScope.Update,
                        ApiScope.Delete,
                        ApiScope.InstructorRead,
                        ApiScope.InstructorWrite,
                        ApiScope.InstructorUpdate,
                        ApiScope.InstructorDelete,
                        ApiScope.SupporterRead,
                        ApiScope.SupporterWrite,
                        ApiScope.SupporterUpdate,
                        ApiScope.SupporterDelete);
                });

                options.AddPolicy(ApiPolicy.ContestOrganizerAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope,
                        ApiScope.InstructorRead,
                        ApiScope.InstructorWrite,
                        ApiScope.InstructorUpdate,
                        ApiScope.InstructorDelete,
                        ApiScope.SupporterRead,
                        ApiScope.SupporterWrite,
                        ApiScope.SupporterUpdate,
                        ApiScope.SupporterDelete);
                });

                options.AddPolicy(ApiPolicy.ExecuteCodeAccess, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(JwtClaimTypes.Scope,
                        ApiScope.Write,
                        ApiScope.Read,
                        ApiScope.InstructorRead,
                        ApiScope.InstructorWrite,
                        ApiScope.SupporterRead,
                        ApiScope.SupporterWrite);
                });

                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();
            });

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            services
                .AddIdentity<User, IdentityRole<Guid>>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.SignIn.RequireConfirmedEmail = false;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireDigit = false;
                })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromDays(2);
            });
        }
    }
}