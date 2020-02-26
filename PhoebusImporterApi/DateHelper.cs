using System;

namespace PhoebusImporterApi.Helpers
{
    public static class DateHelper
    {
        /// <summary>
        /// Return LastDay quando Data inserido for 31, para identificar último dia do mês.
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        public static string ValidateLastDay(int day)
        {
            if(day > 31 || day < 1) 
                throw new Exception($"Dia para validação maior ou menor que o padrão, número do dia: {day}");

            return day == 31 ? "LASTDAY" : day.ToString();
        }


    }
}
