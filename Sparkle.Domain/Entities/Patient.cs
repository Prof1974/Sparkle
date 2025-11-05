using Sparkle.Domain.Common;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Domain.Entities
{
    public class Patient : Person
    {
        private Patient() : base() { }// Required by Entity Framework

        private Patient(string name, Email email) :
            base(name, email)
        {
            
        }

        public static Patient Create(string name, Email email)
        { 
            return new Patient(name, email);
        }
    }
}
