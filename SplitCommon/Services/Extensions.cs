using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SplitCommon.Services
{
    public static class Extensions
    {
        public static DateTime ToBrazilDateTime(this DateTime dateTime)
        {
            DateTimeOffset dateTimeOffset = dateTime;
            var dateBrazil = TimeZoneInfo.ConvertTime(dateTimeOffset, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));

            return dateBrazil.DateTime;
        }
    }
}
