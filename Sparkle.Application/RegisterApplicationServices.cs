using Microsoft.Extensions.DependencyInjection;
using Sparkle.Application.Features.Appointmets.Commands.CancelAppointment;
using Sparkle.Application.Features.Appointmets.Commands.CompleteAppointment;
using Sparkle.Application.Features.Appointmets.Commands.CreateAppointment;
using Sparkle.Application.Features.Appointmets.Commands.SendAppointmentReminder;
using Sparkle.Application.Features.Appointmets.Queries.GetAppointmentDetail;
using Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList;
using Sparkle.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using Sparkle.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using Sparkle.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using Sparkle.Application.Features.Dentists.Commands.CreateDentist;
using Sparkle.Application.Features.Dentists.Commands.DeleteDentist;
using Sparkle.Application.Features.Dentists.Commands.UpdateDentist;
using Sparkle.Application.Features.Dentists.Queries.GetDentistDetail;
using Sparkle.Application.Features.Dentists.Queries.GetDentistsList;
using Sparkle.Application.Features.Patients.Commands.CreatePatient;
using Sparkle.Application.Features.Patients.Commands.DeletePatient;
using Sparkle.Application.Features.Patients.Commands.UpdatePatient;
using Sparkle.Application.Features.Patients.Queries.GetPatientDetail;
using Sparkle.Application.Features.Patients.Queries.GetPatientList;
using Sparkle.Application.Utilities.Common;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application
{
    public static class RegisterApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IMediator, SimpleMediator>();

            #region Dental Office Services

            services.AddScoped<IRequestHandler<CreateDentalOfficeCommand, Guid>, CreateDentalOfficeCommandHandler>();            
            services.AddScoped<IRequestHandler<GetDentalOfficesListQuery, List<DentalOfficesListDTO>>, GetDentalOfficesListQueryHandler>();
            services.AddScoped<IRequestHandler<GetDentalOfficeDetailQuery, DentalOfficeDetailDTO>, GetDentalOfficeDetailQueryHandler>();
            services.AddScoped<IRequestHandler<UpdateDentalOfficeCommand>, UpdateDentalOfficeCommandHandler>();
            services.AddScoped<IRequestHandler<DeleteDentalOfficeCommand>, DeleteDentalOfficeCommandHandler>();

            #endregion Dental Office Services

            #region Patients

            services.AddScoped<IRequestHandler<CreatePatientCommand, Guid>, CreatePatientCommandHandler>();
            services.AddScoped<IRequestHandler<GetPatientsListQuery, PaginatedDTO<PatientListDTO>>, GetPatientsListQueryHandler>();
            services.AddScoped<IRequestHandler<GetPatientDetailQuery, PatientDetailDTO>, GetPatientDetailQueryHandler>();
            services.AddScoped<IRequestHandler<UpdatePatientCommand>, UpdatePatientCommandHandler>();
            services.AddScoped<IRequestHandler<DeletePatientCommand>, DeletePatientCommandHandler>();

            #endregion Patients

            #region Dentists

            services.AddScoped<IRequestHandler<CreateDentistCommand, Guid>, CreateDentistCommandHandler>();
            services.AddScoped<IRequestHandler<GetDentistsListQuery, PaginatedDTO<DentistListDTO>>, GetDentistsListQueryHandler>();
            services.AddScoped<IRequestHandler<GetDentistDetailQuery, DentistDetailDTO>, GetDentistDetailQueryHandler>();
            services.AddScoped<IRequestHandler<UpdateDentistCommand>, UpdateDentistCommandHandler>();
            services.AddScoped<IRequestHandler<DeleteDentistCommand>, DeleteDentistCommandHandler>();

            #endregion Dentists

            #region Appointments

            services.AddScoped<IRequestHandler<CreateAppointmentCommand, Guid>, CreateAppointmentCommandHandler>();
            services.AddScoped<IRequestHandler<GetAppointmentsListQuery, List<AppointmentsListDTO>>, GetAppointmentsListQueryHandler>();
            services.AddScoped<IRequestHandler<GetAppointmentDetailQuery, AppointmentDetailDTO>, GetAppointmentDetailQueryHandler>();
            services.AddScoped<IRequestHandler<CompleteAppointmentCommand>, CompleteAppointmentCommandHandler>();
            services.AddScoped<IRequestHandler<CancelAppointmentCommand>, CancelAppointmentCommandHandler>();
            services.AddScoped<IRequestHandler<SendAppointmentReminderCommand>, SendAppointmentReminderCommandHandler>();

            #endregion Appointments

            return services;
        }
    }
}
