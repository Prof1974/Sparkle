using FluentValidation;

namespace Sparkle.Application.Features.Appointmets.Commands.CreateAppointment
{
    public class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
    {
        public CreateAppointmentCommandValidator()
        {
            RuleFor(x => x.StartDate)
                .GreaterThan(x => x.EndDate).WithMessage("Start date must be before end date");
        }
    }

}
