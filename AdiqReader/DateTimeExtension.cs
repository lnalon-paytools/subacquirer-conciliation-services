using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdiqReader
{
    public static class DateTimeExtension
    {
        public static DateTime ToBrazilDateTime(this DateTime dateTime)
        {
            return TimeZoneInfo.ConvertTime((DateTimeOffset)dateTime, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time")).DateTime;
        }

        public static DateTime GetEndOfDate(this DateTime datetime)
        {
            return datetime.Date.AddDays(1).AddSeconds(-1);
        }
    }
}
