using DateTimeExtensions;
using DateTimeExtensions.WorkingDays;
using Nager.Date;
using Nager.Date.Extensions;
using System;

namespace AdiqReader
{
    public static class DateTimeExtension
    {
        public static DateTime ToBrazilDateTime(this DateTime dateTime)
        {
            return TimeZoneInfo.ConvertTime((DateTimeOffset)dateTime, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time")).DateTime;
        }
        public static DateTime GetNextWorkingDay(this DateTime date)
        {
            while (date.IsHoliday(new WorkingDayCultureInfo("pt-BR")) || date.IsWeekend(CountryCode.BR))
            {
                date = date.AddDays(1);
            }

            return date;
        }

        public static DateTime GetEndOfDate(this DateTime datetime)
        {
            return datetime.Date.AddDays(1).AddSeconds(-1);
        }
    }
}
