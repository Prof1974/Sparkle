using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Persistence.Repositories;
using Sparkle.Persistence.UnitOfWork;

namespace Sparkle.Persistence
{
    public static class RegisterPersistenceServices
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services)
        {
            services.AddDbContext<SparkleDbContext>(options =>
                options.UseSqlServer("name=SparkleConnectionString"));

            services.AddScoped<IDentalOfficeRepository, DentalOfficeRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IDentistRepository, DentistRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentsRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWorkEFCore>();

            return services;
        }
    }
}
