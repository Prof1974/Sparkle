using Sparkle.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Domain.ValueObjects
{
    public class TimeInterval
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        private TimeInterval(DateTime start, DateTime end)
        {            
            this.Start = start;
            this.End = end;
        }

        public static TimeInterval Create(DateTime start, DateTime end)
        {
            if (start > end)
            {
                throw BusinessRuleExceptions.Create("The start time cannot be after the end time");
            }

            return new TimeInterval(start, end);
        }
    }
}
