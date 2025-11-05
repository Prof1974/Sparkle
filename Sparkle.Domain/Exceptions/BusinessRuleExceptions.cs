using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Domain.Exceptions
{
    public class BusinessRuleExceptions : Exception
    {
        private BusinessRuleExceptions(string message) : base(message) 
        { }

        public static BusinessRuleExceptions Create(string message)
        {
            return new BusinessRuleExceptions(message);
        }
    }
}
