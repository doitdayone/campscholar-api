using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Repositories
{
    public static class RepositoriesBootstrapper
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            // regis repositorys
            return services;
        }
    }
}