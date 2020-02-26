using BaseReader.Importer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Batch;
using BaseReader.Bus;
using BaseReader.Ultility;
using RollbarDotNet;
using Exception = System.Exception;
using PhoebusReader;

namespace PhoebusImporter
{
    internal class Program : BaseImporterProgram
    {
        static void Main(string[] args)
        {
            //var bus = new BusHelper();
            var ediPhoebus = new PhoebusEdi();
            //var batchService = new BatchService();

            if (Importer.Active)
            {
                var startAt = DateTime.UtcNow;

                try
                {
                    var files = ediPhoebus.ListFiles(Importer.VanPaymentGateway.Path);

                    if (!files.Any())
                    {
                        SlackNotif.PostMessage(":warning: Não foi listados arquivos para importação.", channel: "#serviços");

                        return;
                    }

                    foreach (var item in files)
                    {
                        var text = Encoding.UTF8.GetBytes(item.Text);

                        var typeFile = ediPhoebus.GetFileType(item.Text);

                        var reader = new StreamReader(new MemoryStream(text), Encoding.UTF8);

                        var fileDecoded = ediPhoebus.DecodeFileNew(typeFile, "", reader);

                        fileDecoded.Import();
                    }

                    //var batch = batchService.CreateBatch(Importer.AcquirerId, files, Importer.Acquirers.Name, Importer.ImporterId, Importer.VanAcquirer.VanId);

                    //if (batch == null)
                    //{
                    //    SlackNotif.PostMessage(":warning: batch não inserido.", channel: "#serviços");

                    //    return;
                    //}

                    var endAt = DateTime.UtcNow;

                    //bus.SendToBus(batch.BatchId, "global-batch");

                    ImporterService.WriteHistory(Importer.ImporterId, files.Count, startAt, endAt, Convert.ToInt32(0));

                    SlackNotif.PostMessage($":white_check_mark: Arquivos importados com sucesso. Total de arquivos: {files.Count:D5}. Importado em {(endAt - startAt):g}. Total MB {ByteArrayCompressionUtility.SizeSuffix(Convert.ToInt64(0), 2) }", channel: "#serviços");

                    //SystemFileService.DeleteAll(files);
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
