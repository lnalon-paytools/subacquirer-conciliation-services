using BaseReader.Batch;
using BaseReader.Bus;
using BaseReader.Importer;
using BaseReader.Storage;
using BaseReader.Ultility;
using FirstDataReader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Edi;
using Hangfire;
using Hangfire.Console;

namespace FirstDataImporter
{
    class Program : BaseImporterProgram
    {
        static void Main(string[] args)
        {
            var teste = new Service1(Importer);
            teste.Debug();

            Console.Read();
        }
    }
}
