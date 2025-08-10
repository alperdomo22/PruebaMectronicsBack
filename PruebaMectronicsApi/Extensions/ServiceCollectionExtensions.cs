using Application.Services;
using Application.Services.Interfaces;
using Infraestructure.Repositories;
using Infraestructure.Repositories.Interfaces;

namespace PruebaMectronicsApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ISubjectService, SubjectService>();
            services.AddScoped<ISubjectInscriptionService, SubjectInscriptionService>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ISubjectRepository, SubjectRepository>();
            services.AddScoped<ISubjectInscriptionRepository, SubjectInscriptionRepository>();
            services.AddScoped<ILogActionsRepository, LogActionsRepository>();

            return services;
        }
    }
}
