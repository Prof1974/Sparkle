using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Commands.DeleteDentist
{
    public class DeleteDentistCommand : IRequest
    {
        public required Guid Id { get; set; }
    }

}
