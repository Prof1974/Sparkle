using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;
using System.Xml.Linq;

namespace Sparkle.Domain.Common
{
    public abstract class Person
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public Email Email { get; private set; } = null!;

        protected Person() { } // Required by Entity Framework Core
        protected Person(string name, Email email)
        {
            EnforceNameBusinessRules(name);
            EnforceEmailBusinessRules(email);            

            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();

        }

        public void UpdateName(string name)
        {
            EnforceNameBusinessRules(name);
            Name = name;
        }

        public void UpdateEmail(Email email)
        {
            EnforceEmailBusinessRules(email);
            Email = email;
        }

        private void EnforceNameBusinessRules(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw BusinessRuleExceptions.Create($"The {nameof(name)} is required.");
        }

        private void EnforceEmailBusinessRules(Email email)
        {
            if (email is null)
                throw BusinessRuleExceptions.Create($"The {nameof(email)} is required.");
        }

    }
}
