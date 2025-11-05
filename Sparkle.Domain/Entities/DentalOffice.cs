using Sparkle.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Domain.Entities
{
    public class DentalOffice
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;

        private DentalOffice(string name)
        {
            Name = name;
        }

        public static DentalOffice Create(string name)
        {
            EnforeNameBusinessRules(name);

            return new DentalOffice(name);
        }

        public void UpdateName(string name)
        {
            EnforeNameBusinessRules(name);
            Name = name;
        }

        private static void EnforeNameBusinessRules(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw BusinessRuleExceptions.Create($"The {nameof(name)} is required.");

            if (name.Length > 255)
                throw BusinessRuleExceptions.Create($"The length of {nameof(name)} exceeds the maximum number of characters allowed for {nameof(name)}.");
        }

    }
}
