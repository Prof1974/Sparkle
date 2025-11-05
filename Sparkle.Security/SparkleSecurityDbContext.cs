using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sparkle.Security.Models;

namespace Sparkle.Security
{
    public class SparkleSecurityDbContext : IdentityDbContext<User>
    {
        public SparkleSecurityDbContext(DbContextOptions<SparkleSecurityDbContext> options) : base(options)
        {
        }

        protected SparkleSecurityDbContext()
        {
        }
    }
}
