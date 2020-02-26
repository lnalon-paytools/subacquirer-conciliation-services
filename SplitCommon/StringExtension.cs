using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SplitCommon
{
    public static class StringExtension
    {
        public static DateTime ToDate(this string value)
        {
            return ConvertDateTime(value, "yyyyMMdd");
        }

        public static DateTime ToDateTime(this string value)
        {
            return ConvertDateTime(value, "yyyyMMddHHmmss");
        }

        public static bool ToBool(this string value)
        {
            return Convert.ToBoolean(value);
        }

        public static int ToInt(this string value)
        {
            return Convert.ToInt32(value);
        }

        static DateTime ConvertDateTime(this string value, string format)
        {
            DateTime dateTime;

            return DateTime.TryParseExact(value, format, new DateTimeFormatInfo(), DateTimeStyles.None, out dateTime) ? dateTime : default(DateTime);
        }
    }
}
