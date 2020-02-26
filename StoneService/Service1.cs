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
using BaseReader.Context;
using BaseReader.Services;

namespace StoneService
{
    public partial class Service1 : ServiceBase
    {
        private Importer _importer;
        private ImporterService _importerService;
        //private List<ThreadProcess> threadProcess = new List<ThreadProcess>();
        private bool _process;
        //private ConnectionMultiplexer redis;
        //private StackExchangeRedisCacheClient cacheClient;

        public Thread ServiceTh;

        public Service1()
        {
            InitializeComponent();
        }

        public Service1(Importer importer, ImporterService importerService)
        {
            _importer = importer;
            _importerService = importerService;
            ServiceTh = new Thread(Run);

            //redis = ConnectionMultiplexer.Connect("veripag-redis-br-so.redis.cache.windows.net:6380,password=9fR72xQyabwQHvN8MWeBfzXKntDAP+yXBQOSy2vlNfA=,ssl=True,abortConnect=False");
            //var serializerw = new NewtonsoftSerializer();
            //cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

            InitializeComponent();
        }

        private void Run()
        {
            var stoneApiService = new StoneReader.Api.StoneApiService();

            var file = stoneApiService.GetFile();
            var proces = new StoneReader.Process();

            proces.Conciliate(file, _importer);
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

            //foreach (var item in threadProcess)
            //{
            //    item.Thrd.Join();
            //}

            ServiceTh.Join();
        }
    }
}
