using Sparkle.Domain.Entities;
using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Test.Domain.Entities
{
    [TestClass]
    public class DentistTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_NullName_throws()
        {
            var email = Email.Create("henkhavenga@gmail.com");
            Dentist.Create(null!, email);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_NullEmail_throws()
        {
            Dentist.Create("Henk", email:null!);
        }

        [TestMethod]
        public void Constructor_ValidDentist_NoExceptions()
        {
            var email = Email.Create("henkhavenga@gmail.com");
            Dentist.Create("Henk", email);
        }
    }
}
