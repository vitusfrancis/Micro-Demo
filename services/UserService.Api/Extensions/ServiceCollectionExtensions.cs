
using UserService.Application.Interfaces;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;
using UserService.Infrastructure.Repositories;
using UserService.Application.Mapping;
using FluentValidation;

using UserService.Application.Validators;

namespace UserService.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(UserProfile).Assembly);
            services.AddValidatorsFromAssembly(typeof(CreateUserDtoValidator).Assembly);
            return services;
        }

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            //var assembly = AppDomain.CurrentDomain.Load("UserService.Infrastructure");
            services.AddDbContext<UserService.Infrastructure.Data.AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("UserServiceDb")));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<UserService.Application.Interfaces.IUserService, UserService.Infrastructure.Services.UserServiceImpl>();

            return services;
        }
    }
}
