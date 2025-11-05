using Microsoft.EntityFrameworkCore;
using Sparkle.Domain.Entities;

namespace Sparkle.Persistence
{
    public class SparkleDbContext : DbContext
    {
        public SparkleDbContext(DbContextOptions<SparkleDbContext> options) : base(options)
        {
        }

        protected SparkleDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SparkleDbContext).Assembly);
        }

        public DbSet<DentalOffice> DentalOffices { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Dentist> Dentists { get; set; }

        public DbSet<Appointment> Appointments { get; set; }
    }
}
