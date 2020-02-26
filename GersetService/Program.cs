using BaseReader.Importer;
using BaseReader.Services;
using GersetService.Api;
using RestEase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GersetService
{
    class Program : BaseImporterProgram
    {
        private const string Host = "https://app.ger7.com.br/";
        static readonly int GatewayId = Convert.ToInt32(Importer.PaymentGatewayId);
        static IGersetApi _IGersetApi;

        static void Main(string[] args)
            {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var threadProcess = new List<ThreadProcess>();

            _IGersetApi = RestClient.For<IGersetApi>(Host);

            if (Importer.Active)
            {
                while (true)
                {
                    try
                    {
                        var nowDate = DateTime.Now;
                        var runDate = nowDate;
                        var lastRunDate = ImporterService.GetLastRunDate(Importer.ImporterId);

                        if (lastRunDate == null)
                        {
                            lastRunDate = StartOfDay(runDate);
                        }

                        if (lastRunDate.Value.Day < runDate.Day)
                        {
                            runDate = EndOfDay(Convert.ToDateTime(lastRunDate));
                        }

                        if (runDate.ToString("yyyy/MM/dd HH:mm:ss") == Convert.ToDateTime(lastRunDate).ToString("yyyy/MM/dd HH:mm:ss"))
                        {
                            lastRunDate = StartOfDay(Convert.ToDateTime(runDate.AddDays(1)));
                            runDate = nowDate;
                        }

                        var gatewayService = new GatewayService();

                        var tokens = gatewayService.GetTokenByGatewayId(GatewayId).ToList();

                        //var datIni = new DateTime(2019, 12, 10);
                        //var dtHoje = new DateTime(2019, 12, 16);
                        //var listDate = new List<DateTime>();

                        //for (int i = 0; i < (dtHoje - datIni).TotalDays; i++)
                        //{
                        //    listDate.Add(datIni.AddDays(i));
                        //}

                        //var token = tokens.FirstOrDefault();

                        //foreach (var item in listDate)
                        //{
                        //    var process = new ThreadProcess(_IGersetApi, token.CompanyId, token.Key, Convert.ToDateTime(item), item, GatewayId);

                        //    threadProcess.Add(process);

                        //    System.Threading.Thread.Sleep(120000);
                        //}

                        foreach (var token in tokens)
                        {
                            Console.WriteLine($"Company: {token.CompanyId}");

                            var process = new ThreadProcess(_IGersetApi, token.CompanyId, token.Key, Convert.ToDateTime(lastRunDate), runDate, GatewayId);

                            threadProcess.Add(process);

                            System.Threading.Thread.Sleep(120000);
                        }

                        while (threadProcess.Any(r => r.Running))
                        {
                            System.Threading.Thread.Sleep(20000);
                        }

                        ImporterService.WriteRunDate(Importer.ImporterId, runDate);
                        ImporterService.WriteHistory(Importer.ImporterId, 0, runDate, DateTime.UtcNow, 0);

                        System.Threading.Thread.Sleep(120000);
                    }
                    catch (Exception ex)
                    {
                        ImporterService.WriteError(Importer.ImporterId, "ERROR", ex.Message, ex.InnerException?.Message, ex.StackTrace);
                    }
                }
            }

            Console.Read();
        }

        public static DateTime StartOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        public static DateTime EndOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 59);
        }
    }
}
