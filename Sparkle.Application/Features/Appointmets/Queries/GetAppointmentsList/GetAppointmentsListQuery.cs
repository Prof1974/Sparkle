using Sparkle.Application.Utilities.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList
{
    public class GetAppointmentsListQuery : AppointmentsFilterDTO, IRequest<List<AppointmentsListDTO>>
    {
    }

}
