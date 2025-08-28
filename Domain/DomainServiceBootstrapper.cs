using Core.Email.Interfaces;
using Core.Services;
using Domain.Commons;
using Domain.Email;
using Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Domain
{
    public static class DomainServiceBootstrapper
    {
        public static IServiceCollection RegisterDomainService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IContestService, ContestService>();
            services.AddScoped<ITeamService, TeamService>();
            services.AddScoped<ITopicService, TopicService>();
            services.AddScoped<IProblemService, ProblemService>();
            services.AddScoped<IProblemCategoryService, ProblemCategoryService>();
            services.AddScoped<ISubmissionService, SubmissionService>();
            services.AddScoped<ISubmissionHistoryService, SubmissionHistoryService>();
            services.AddScoped<ITestCaseService, TestCaseService>();
            services.AddScoped<IGradingService, GradingService>();
            services.AddScoped<ITeamInvolvementService, TeamInvolvementService>();
            services.AddScoped<IUserAchievementService, UserAchievementService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IClassroomService, ClassroomService>();
            services.AddScoped<ICollaborationService, CollaborationService>();
            services.AddScoped<IClassroomTopicService, ClassroomTopicService>();
            services.AddScoped<IClassroomStudentService, ClassroomStudentService>();
            services.AddScoped<ICheatLogService, CheatLogService>();

            services.AddSingleton(_ =>
            {
                return new List<IEmailClassifier>()
                {
                        new EmailVerificationTemplate(),
                        new ResetPasswordTemplate(),
                };

            });

            AddConfigOptions(ref services, configuration);

            return services;
        }

        private static void AddConfigOptions(ref IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<StorageConfig>(
                configuration.GetSection(StorageConfig.SectionKey)
            );
        }
    }
}