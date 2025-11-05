using FluentValidation.Results;


namespace Sparkle.Application.Exceptions
{
    public class CustomValidationException : Exception
    {
        public List<string> ValidationErrors { get; set; } = [];

        public CustomValidationException(string errorMessage)
        {
            ValidationErrors.Add(errorMessage);
        }

        public CustomValidationException(ValidationResult validationResult) 
        {
            foreach (var validationError in validationResult.Errors)
            {
                ValidationErrors.Add(validationError.ErrorMessage);
            }
        }
    }
}
