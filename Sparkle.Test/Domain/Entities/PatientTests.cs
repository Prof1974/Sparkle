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
    public class PatientTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_NullName_Throws()
        {
            var email = Email.Create("zonia.kruger@gmail.com");
            Patient.Create(null!, email);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_NullEmail_Throws()
        {
            Patient.Create("Zonia", null!);
        }

        [TestMethod]
        public void Constructor_ValidPatient_NoExceptions()
        {
            var email = Email.Create("zonia.kruger@gmail.com");
            Patient.Create("Zonia", email);
        }
    }
}
