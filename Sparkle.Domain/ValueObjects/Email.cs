using Sparkle.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Sparkle.Domain.ValueObjects
{
    public record Email
    {
        public string Value { get; } = null!;

        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw BusinessRuleExceptions.Create($"The {nameof(email)} is required.");

            if (!isValidEmail(email))
                throw BusinessRuleExceptions.Create($"The {nameof(email)} is not valid.");

            return new Email(email);
        }

        
        private Email() { } // Required by Entity Framework

        private Email(string email)
        {            
            Value = email;
        }

        private static bool isValidEmail(string email)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(email);
        }
    }
}
