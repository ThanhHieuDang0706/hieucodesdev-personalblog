using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Shared.Infrastructure.Middleware;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommonInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("DefaultCors", builder =>
                builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
        });

        // Rate limiting (basic fixed window)
        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("fixed", opt =>
            {
                opt.Window = TimeSpan.FromSeconds(1);
                opt.PermitLimit = 100;
                opt.QueueLimit = 0;
            });
        });

        // Resilient HTTP (standard resilience handler for .NET 8/9)
        services.AddHttpClient("default")
            .AddStandardResilienceHandler();

        // Health checks
        services.AddHealthChecks();

        return services;
    }

    // Standard resilience is configured via AddStandardResilienceHandler(); customize if needed.

    public static IApplicationBuilder UseCommonMiddleware(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseCors("DefaultCors");
        app.UseRateLimiter();
        return app;
    }
}
