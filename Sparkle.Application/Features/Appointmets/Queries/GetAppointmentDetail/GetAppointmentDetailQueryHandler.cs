using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentDetail
{
    public class GetAppointmentDetailQueryHandler : IRequestHandler<GetAppointmentDetailQuery, AppointmentDetailDTO>
    {
        private readonly IAppointmentRepository repository;

        public GetAppointmentDetailQueryHandler(IAppointmentRepository repository)
        {
            this.repository = repository;
        }

        public async Task<AppointmentDetailDTO> Handle(GetAppointmentDetailQuery request)
        {
            var appointment = await repository.GetById(request.Id);

            if (appointment is null)
            {
                throw new NotFoundException();
            }

            return appointment.ToDto();
        }
    }

}
