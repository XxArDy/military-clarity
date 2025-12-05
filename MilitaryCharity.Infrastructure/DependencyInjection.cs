using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Payments.Interfaces;
using MilitaryCharity.Infrastructure.DomainEvents;
using MilitaryCharity.Infrastructure.Options;
using MilitaryCharity.Infrastructure.Payments;
using MilitaryCharity.Infrastructure.Persistence;
using MilitaryCharity.Infrastructure.Services;

namespace MilitaryCharity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDomainEventsDispatcher, DomainEventsDispatcher>();
        services.Configure<LiqPayOptions>(options =>
            configuration.GetSection(LiqPayOptions.SectionName).Bind(options));
        services.AddScoped<ILiqPayService, LiqPayService>();
        services.AddSingleton<IRandomizer, CryptographicRandomizer>();

        var connectionString = configuration.GetConnectionString("Database")
            ?? "Host=localhost;Port=5432;Database=military_charity;Username=postgres;Password=postgres";

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString, builder =>
            {
                builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IPasswordHasher, Services.PasswordHasher>();
        services.AddScoped<IJwtTokenService, Services.JwtTokenService>();
        services.AddScoped<ITokenService, Services.TokenService>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, Services.CurrentUserService>();
        services.AddScoped<IFileUploadService, Services.FileUploadService>();

        return services;
    }
}

