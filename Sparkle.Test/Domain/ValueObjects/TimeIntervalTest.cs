using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Test.Domain.ValueObjects
{
    [TestClass]
    public class TimeIntervalTest
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_StartIsAfterEnd_Throws()
        {
            TimeInterval.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(-1));
        }

        [TestMethod]
        public void Constructor_ValidTimeInterval_NoExceptions()
        {
            TimeInterval.Create(DateTime.UtcNow, DateTime.UtcNow.AddHours(1));
        }
    }
}
