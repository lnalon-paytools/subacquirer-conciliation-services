using BaseReader.Context;
using BaseReader.Importer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace GSurfService
{
    class Program : BaseImporterProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("5817;101-brcash", "5842088f-3223-16b1-ffe9-95b540341b4a");

            //if (Importer.Active)
            //{
            //    if (!System.Diagnostics.Debugger.IsAttached)
            //    {
            //        ServiceBase[] ServicesToRun;
            //        ServicesToRun = new ServiceBase[]
            //        {
            //            new Service1(Importer,ImporterService)
            //        };
            //        ServiceBase.Run(ServicesToRun);
            //    }
            //    else
            //    {
            new Service1(Importer, ImporterService).Debug();
            //    }
            //}
            //else
            //{
            //    WriteLogEntry($"Importer (GSurfService) not active. id:{Importer.ImporterId}");
            //}
        }
    }
}
