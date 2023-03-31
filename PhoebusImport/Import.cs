using BaseReader.Context;
using BaseReader.Services;
using PhoebusReader.Api;
using RestEase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoebusImport
{
    public class Import
    {
        public int Gatewayid { get; }
        private const string Host = "https://phoebus.paystore.com.br/api/";
        static IPhoebusApi _phoebusApi;
        private Importer Importer;
        private ImporterService ImporterService;

        public Import(Importer importer, ImporterService importerService,int gatewayid)
        {
            Gatewayid = gatewayid;
            Importer = importer;
            ImporterService = importerService;
        }

        public void ImportSale()
        {
            var threadProcess = new List<ThreadProcess>();

            _phoebusApi = RestClient.For<IPhoebusApi>(Host);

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
                        var tokens = gatewayService.GetTokenByGatewayId(5).ToList();

                        foreach (var token in tokens)
                        {
                            var process = new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(lastRunDate), runDate, Gatewayid,"",false);
                            

                            threadProcess.Add(process);
                             process = new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(lastRunDate), runDate, Gatewayid,"",true);
                        }

                        while (threadProcess.Any(r => r.Running))
                        {
                            System.Threading.Thread.Sleep(15000);
                        }

                        ImporterService.WriteRunDate(Importer.ImporterId, runDate);
                        ImporterService.WriteHistory(Importer.ImporterId, 0, runDate, DateTime.UtcNow, 0);

                        System.Threading.Thread.Sleep(15000);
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
