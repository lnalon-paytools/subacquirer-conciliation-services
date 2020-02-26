using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Notification;
using BaseReader.Services;
using RollbarDotNet;

namespace BaseReader.Importer
{
    public abstract class BaseImporterProgram
    {
        public static EventLog EventLogService;
        public static string Assembly;
        public static ImporterService ImporterService = new ImporterService();
        public static Context.Importer Importer;
        public static  SlackNotification SlackNotif;

        static BaseImporterProgram()
        {
            Assembly = System.Reflection.Assembly.GetEntryAssembly().GetName().Name;

            Importer = ImporterService.GetImporter(Assembly);

            CrateLogger();

            if (Importer != null)
            {
                //SlackNotif = new SlackNotification(Importer.SlackNotification);
            }
            else
            {
                //WriteLogEntry($"Importer null.");
            }
        }

        public static void CrateLogger()
        {
            //if (!EventLog.SourceExists(Assembly))
            //{
            //    EventLog.CreateEventSource(Assembly, "Application");
            //}

            //EventLogService = new EventLog
            //{
            //    Source = Assembly,
            //    Log = "Application"
            //};

            //EventLogService.WriteEntry($"{Assembly} Started");
        }

        public static void WriteLogEntry(string log)
        {
            //EventLogService.WriteEntry($"{log}");
        }
    }
}
