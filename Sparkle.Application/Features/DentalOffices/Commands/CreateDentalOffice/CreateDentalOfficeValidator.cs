using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Features.DentalOffices.Commands.CreateDentalOffice
{
    public class CreateDentalOfficeValidator : AbstractValidator<CreateDentalOfficeCommand>
    {
        public CreateDentalOfficeValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("The field {PropertyName} is required.");
        }
    }
}
