using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Test.Domain.ValueObjects
{
    [TestClass]
    public class EmailTest
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_NullEmail_Throws()
        {
            Email.Create(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_EmptyEmail_Throws()
        {
            Email.Create("");
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_WhitespaceEmail_Throws()
        {
            Email.Create(" ");
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_InvalidEmail_Throws() 
        {
            Email.Create("havengahenk.gmail.com");
        }

        [TestMethod]
        public void Constructor_ValidEmail_NoExceptions() 
        {
            Email.Create("havengahenk@gmail.com");
        }
    }
}
