using TodoApp.Application.Contracts;
using TodoApp.Application.Interfaces;
using TodoApp.Application.Services;
using TodoApp.Application.Utilities;
using TodoApp.Infrastructure.Common;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTodoAppServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<ISafeExecuter, SafeExecutor>();

            // Add other services here
            return services;
        }
    }
}
