using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sparkle.Application.Contracts.Security;
using Sparkle.Security.Models;
using Sparkle.Security.Services;

namespace Sparkle.Security
{
    public static class RegisterSecurityServices
    {
        public static void AddSecurityServices(this IServiceCollection services)
        {
            services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorization(options =>
            {
                options.AddPolicy("isadmin", policy => policy.RequireClaim("isadmin"));
            });

            services.AddDbContext<SparkleSecurityDbContext>(options =>
            options.UseSqlServer("name=SparkleConnectionString"));

            services.AddIdentityCore<User>()
                .AddEntityFrameworkStores<SparkleSecurityDbContext>()
                .AddApiEndpoints();

            services.AddTransient<IUserService, UserService>();
            services.AddHttpContextAccessor();
        }
    }
}
