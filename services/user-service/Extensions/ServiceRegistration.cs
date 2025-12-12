using Microsoft.EntityFrameworkCore;
using user_service.Data;
using user_service.Infrastructure;
using user_service.Services.Interfaces;


namespace UserService.Extensions;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        //services.AddDbContext<AppDbContext>(options =>
        //    options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        //services.AddScoped<IUserService, UserService.Services.UserService>();
        //services.AddSingleton<PasswordHasher>();
        //services.AddSingleton<JwtTokenGenerator>();

        return services;
    }
}
