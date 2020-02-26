using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PhoebusImporterApi
{
    public static class CustomExtensions
    {

        public static DateTimeOffset ToBrazilTimeZone(this DateTime dateTime)
        {
            DateTimeOffset dateTimeOffset = dateTime;
            var dateBrazil = new DateTimeOffset(dateTimeOffset.DateTime, TimeSpan.FromHours(-3));
            dateBrazil = TimeZoneInfo.ConvertTime(dateBrazil, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));

            return dateBrazil;
        }

        /// <summary>
        /// Data para formato ISO em string.
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToIsoReadable(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH':'mm':'ss");
        }

        /// <summary>
        /// Tranforma uma string para capitalizado.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ToTitleCase(this string str)
        {
            var result = str;
            if (!string.IsNullOrEmpty(str))
            {
                var words = str.Split(' ');
                for (var index = 0; index < words.Length; index++)
                {
                    var s = words[index];
                    if (s.Length > 0)
                    {
                        words[index] = s[0].ToString().ToUpper() + s.Substring(1);
                    }
                }
                result = string.Join(" ", words);
            }
            return result;
        }

        /// <summary>
        /// Data UTC para data GTM-3 Brasil.
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime ToBrazilDateTime(this DateTime dateTime)
        {
            DateTimeOffset dateTimeOffset = dateTime;
            var dateBrazil = TimeZoneInfo.ConvertTime(dateTimeOffset, TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));

            return dateBrazil.DateTime;
        }

        /// <summary>
        /// Data UTC para data GTM-3 Brasil em formato de string.
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToGmtDate(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss zzz", (IFormatProvider)System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Remove acentuação de uma string.
        /// </summary>
        /// <param name="text">String</param>
        /// <returns>String sem acentuação.</returns>
        public static string RemoveAccents(this string text)
        {
            var sbReturn = new StringBuilder();
            var arrayText = text.Normalize(NormalizationForm.FormD).ToCharArray();

            foreach (var letter in arrayText)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark)
                    sbReturn.Append(letter);
            }

            return sbReturn.ToString();
        }

        /// <summary>
        /// Identifica se uma data está em um range.
        /// </summary>
        /// <param name="betweenDate">Data para verificação.</param>
        /// <param name="startDate">Data inicial.</param>
        /// <param name="endDate">Data Final.</param>
        /// <returns>Verdadeiro se a data estiver no range.</returns>
        public static bool IsBetweenDates(DateTime betweenDate, DateTime startDate, DateTime endDate)
        {
            return startDate.Ticks > betweenDate.Ticks && betweenDate.Ticks > endDate.Ticks;
        }

        /// <summary>
        /// Normaliza um string.
        /// </summary>
        /// <param name="value">string de entrada.</param>
        /// <returns>String normalizada.</returns>
        public static string NormalizeString(string value)
        {
            var normalizedFormD = value.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            for (var i = 0; i < normalizedFormD.Length; i++)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(normalizedFormD[i]);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(normalizedFormD[i]);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// Substitui todos os caracteres não-alfanumérico por um espaço.
        /// </summary>
        /// <param name="name">String.</param>
        /// <returns>String normalizada.</returns>
        public static string EscapeName(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                name = NormalizeString(name);

                // Replaces all non-alphanumeric character by a space
                var builder = new StringBuilder();
                foreach (var t in name)
                {
                    builder.Append(char.IsLetterOrDigit(t) ? t : ' ');
                }

                name = builder.ToString();

                // Replace multiple spaces into a single dash
                name = Regex.Replace(name, @"[ ]{1,}", @"-", RegexOptions.None);
            }

            return name;
        }


    }
}