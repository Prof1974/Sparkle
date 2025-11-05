using Sparkle.Domain.Common;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Domain.Entities
{
    public class Dentist : Person
    {    
        private Dentist() { } // Required by Entity Framework Core

        private Dentist(string name, Email email):
            base(name, email)
        {
            
        }

        public static Dentist Create(string name, Email email)
        {
            return new Dentist(name, email);
        }
    }
}
