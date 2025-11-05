using Sparkle.Application.Utilities.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Features.DentalOffices.Commands.UpdateDentalOffice
{
    public class UpdateDentalOfficeCommand : IRequest
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }

    }
}
