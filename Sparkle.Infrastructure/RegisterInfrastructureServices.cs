using Sparkle.Application.Notifications;
using Sparkle.Infrastructure.Notifications;
using Microsoft.Extensions.DependencyInjection;

namespace Sparkle.Infrastructure
{
    public static class RegisterInfrastructureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<INotifications, EmailService>();
            return services;
        }
    }
}