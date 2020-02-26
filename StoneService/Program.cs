using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Importer;

namespace StoneService
{
    class Program : BaseImporterProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            if (Importer.Active)
            {
                if (!System.Diagnostics.Debugger.IsAttached)
                {
                    ServiceBase[] ServicesToRun;
                    ServicesToRun = new ServiceBase[]
                    {
                        new Service1(Importer,ImporterService)
                    };
                    ServiceBase.Run(ServicesToRun);
                }
                else
                {
                    new Service1(Importer, ImporterService).Debug();
                }
            }
            else
            {
                WriteLogEntry($"Importer (PhoebusService) not active. id:{Importer.ImporterId}");
            }
        }
    }
}
