using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Commands.CreateDentist
{
    public class CreateDentistCommand : IRequest<Guid>
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
    }

}
