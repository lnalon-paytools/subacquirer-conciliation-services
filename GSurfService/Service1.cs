using BaseReader.Context;
using BaseReader.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GSurfService.Dto;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin.Hosting;
using GSurfReader;
using System.Windows.Forms;

namespace GSurfService
{
    public partial class Service1 : ServiceBase
    {
        private readonly Importer _importer;
        private readonly ImporterService _importerService;
        private readonly List<ThreadProcess> _threadProcess = new List<ThreadProcess>();
        private bool _process;
        private readonly int _gatewayId;
        //private ConnectionMultiplexer _redis;
        //private StackExchangeRedisCacheClient _cacheClient;
        public Thread ServiceTh;

        public Service1()
        {
            InitializeComponent();
        }

        public Service1(Importer importer, ImporterService importerService)
        {
            _importer = importer;
            _importerService = importerService;
            _gatewayId = Convert.ToInt32(_importer.PaymentGatewayId);

            ServiceTh = new Thread(Run);

            //_redis = ConnectionMultiplexer.Connect("veripag-conciliation.redis.cache.windows.net:6380,password=t80bg67bV1sNtxfwvdjlAINFXIcQheYeFXEjg4EGpdM=,ssl=True,abortConnect=False");
            //var serializerw = new NewtonsoftSerializer();
            //_cacheClient = new StackExchangeRedisCacheClient(_redis, serializerw, 0);

            InitializeComponent();
        }

        private void Run()
        {
            //var url = "http://localhost:8089";

            //using (WebApp.Start(url))
            //{
            while (true)
            {
                if (_process == false)
                {
                    //_redis.Close();
                    //_redis.Dispose();

                    return;
                }

                try
                {
                    var nowDate = DateTime.Now;
                    var runDate = nowDate;
                    var lastRunDate = _importerService.GetLastRunDate(_importer.ImporterId);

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

                    //var gatewayService = new GatewayService();
                    //var tokens = gatewayService.GetTokenByGatewayId(6).ToList();

                    //var companyDb = new CompanyData.backofficeEntities();

                    //IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<MyHub>();

                    //hubContext.Clients.All.heartbeat();

                    var gatewayService = new GatewayService();

                    var tokens = gatewayService.GetTokenByGatewayId(_gatewayId).ToList();

                    ////var token = tokens.FirstOrDefault();
                    foreach (var token in tokens)
                    {
                        var process = new ThreadProcess(token.CompanyId, token.Key, Convert.ToDateTime(lastRunDate), runDate, _gatewayId);

                        _threadProcess.Add(process);
                    }

                    while (_threadProcess.Any(r => r.Running))
                    {
                        Console.WriteLine(@"Aguardando process....");

                        System.Threading.Thread.Sleep(150000);
                    }

                    #region REPROCESSAR 


                    //var frm = new frmRetroative();
                    //var doit = true;
                    //while (doit)
                    //{
                    //    frm.ShowDialog();
                    //    if (frm._valid)
                    //        doit = false;

                    //}

                    //var datIni = frm._dtIni;
                    //var dtHoje = frm._dtFim;

                    //var listDate = new List<DateTime>();

                    //for (int i = 0; i < (dtHoje - datIni).TotalDays; i++)
                    //{
                    //    listDate.Add(datIni.AddDays(i));
                    //}

                    //////listDate.Add(new DateTime(2020, 06, 19));
                    //////listDate.Add(new DateTime(2020, 06, 20));



                    //foreach (var date in listDate)
                    //{

                    //    foreach (var token in tokens)
                    //    {
                    //        var process = new ThreadProcess(token.CompanyId, token.Key, Convert.ToDateTime(date), date, _gatewayId, true);

                    //        _threadProcess.Add(process);
                    //        while (_threadProcess.Any(r => r.Running))
                    //        {
                    //            Console.WriteLine(@"Aguardando process....");

                    //            System.Threading.Thread.Sleep(15000);
                    //        }
                    //    }

                    //}
                    //Console.WriteLine("Pressione qualquer tecla para sair...");
                    //Console.ReadKey();
                    //Environment.Exit(0);

                    #endregion

                    Console.WriteLine("Fim, aguarde a proxima execução...");


                    _importerService.WriteRunDate(_importer.ImporterId, runDate);
                    _importerService.WriteHistory(_importer.ImporterId, 0, runDate, DateTime.UtcNow, 0);

                    System.Threading.Thread.Sleep(15000);
                }
                catch (Exception ex)
                {
                    _importerService.WriteError(_importer.ImporterId, "ERROR", ex.Message, ex.InnerException?.Message, ex.StackTrace);
                }
            }
            //}
        }

        public static DateTime StartOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        public static DateTime EndOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 59);
        }

        public void Debug()
        {
            OnStart(null);
        }

        protected override void OnStart(string[] args)
        {
            _process = true;

            ServiceTh.Start();
        }

        protected override void OnStop()
        {
            _process = false;

            foreach (var item in _threadProcess)
            {
                item.Thrd.Join();
            }

            ServiceTh.Join();
        }
    }
}
