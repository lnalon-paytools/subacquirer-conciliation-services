using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using Hangfire;
using Hangfire.Console;
using Hangfire.Server;
using Unity;

namespace FirstDataImporter
{
    public partial class Service1 : ServiceBase
    {
        private BackgroundJobServer _server;
        private readonly Importer _importer;

        public Service1(Importer importer)
        {
            _importer = importer;
            InitializeComponent();

            GlobalConfiguration.Configuration.UseActivator(new MyUnityJobActivator(new UnityContainer()));

            GlobalConfiguration.Configuration.UseSqlServerStorage("data source=veripag-central-us.database.windows.net;initial catalog=hangfire_live;persist security info=True;user id=veripag;password=b+8-rutRA7He;MultipleActiveResultSets=True;App=HangFire").UseConsole();
        }

        public void Debug()
        {
            _server = new BackgroundJobServer();

            var jobId = $"JB-{_importer.Name}";

            RecurringJob.AddOrUpdate<IJobs>(jobId, f => f.RunTestA(null, _importer.ImporterId, _importer.VanAcquirer.VanId), Cron.MinuteInterval(2), TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));
        }

        protected override void OnStart(string[] args)
        {
            _server = new BackgroundJobServer();

            RecurringJob.AddOrUpdate<IJobs>(f => f.RunTestA(null, _importer.ImporterId, _importer.VanAcquirer.VanId), Cron.MinuteInterval(1), TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));
        }

        protected override void OnStop()
        {
            _server.Dispose();
        }
    }
}
