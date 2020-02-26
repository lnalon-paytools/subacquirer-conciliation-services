using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Importer;
using BaseReader.Ultility;
using Hangfire;
using Newtonsoft.Json;
using PhoebusReader.Api;
using PhoebusReader.Api.Models;
using RestEase;
using RollbarDotNet;
using unirest_net.http;
using Exception = System.Exception;

namespace PhoebusImporterApi
{
    class Program : BaseImporterProgram
    {
        static void Main(string[] args)
        {

            Import();
            //GlobalConfiguration.Configuration.UseSqlServerStorage("data source=veripag-central-us.database.windows.net;initial catalog=Hangfire;persist security info=True;user id=veripag;password=b+8-rutRA7He;MultipleActiveResultSets=True;App=HangFire");

            //using (var server = new BackgroundJobServer())
            //{
            //    RecurringJob.AddOrUpdate(() => Import(), Cron.MinuteInterval(5));

            //    Console.WriteLine("Hangfire Server started. Press any key to exit...");
            //    Console.ReadKey();
            //}
        }

        public static List<DateTime> GetDates(int year, int month)
        {
            return Enumerable.Range(1, DateTime.DaysInMonth(year, month))  // Days: 1, 2 ... 31 etc.
                .Select(day => new DateTime(year, month, day)) // Map each day to a date
                .ToList(); // Load dates into a list
        }

        public static void Import()
        {
            var api = new PhoebusApiService();
            var lastRunDate = ImporterService.GetLastRunDate(Importer.ImporterId);

            var lastDate = lastRunDate ?? DateTime.Now;
            var endDate = DateTime.Now;

            if (Importer.Active)
            {
                var startAt = DateTime.Now;

                try
                {
                    //var mess = new int[] { 6 };

                    //foreach (var item in mess)
                    //{
                    //    var dates = GetDates(2018, item);

                    //    foreach (var dia in dates)
                    //    {

                    //        if (dia.Day == 11)
                    //        {
                                Console.WriteLine(startAt);

                                var elements = api.ImportPayments(lastDate, lastDate.TimeOfDay, new TimeSpan(23,59,59));
                    //        }
                    //    }
                    //}

                    var endAt = DateTime.Now;

                    ImporterService.WriteHistory(Importer.ImporterId, elements, startAt, endAt, Convert.ToInt32(0));

                    SlackNotif.PostMessage($":white_check_mark: Vendas importadas (Xpago). Importado em {(endAt - startAt):g}.", channel: "#serviços");

                    ImporterService.WriteRunDate(Importer.ImporterId, startAt);


                }
                catch (Exception ex)
                {
                    Rollbar.Report(ex, ErrorLevel.Error);
                }
            }
            else
            {
                WriteLogEntry($"Importer not active.");
            }
        }
    }
}
