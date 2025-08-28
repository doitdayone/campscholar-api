using CleanBase.Core.Services.Jobs;
using Core.BackgroundServices;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Jobs
{
    public static class JobBoostrapper
    {
        public static IServiceCollection RegisterJobConsumers(this IServiceCollection services)
        {
            services.AddSingleton<IProcessingJobConsumer, JobRegisterService>();
            services.AddHostedService<ContestStatusUpdater>();
            return services;
        }
    }
}
