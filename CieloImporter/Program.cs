using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader;
using BaseReader.Bus;
using BaseReader.Context;
using BaseReader.Services;
using BaseReader.Models;
using CieloReader;
using BaseReader.Edi;
using RollbarDotNet;
using BaseReader.Importer;
using BaseReader.Batch;

namespace CieloImporter
{
    internal class Program : BaseImporterProgram
    {
        private static void Main(string[] args)

        {
            var bus = new BusHelper();
            var ediGlobal = new CieloEdi();
            var batchService = new BatchService();
            var globalEdi = new CieloEdi();
            var db = new BaseReader.Context.new_conciliationEntities();


            var startAt = DateTime.UtcNow;

            //try
            //{
                var files = ediGlobal.ListFiles(@"C:\Users\veripag\Desktop\7146");

                foreach (var item in files)
                {
                    using (var transaction = db.Database.BeginTransaction())
                    {
                        //try
                        //{
                            //var batchId = Convert.ToInt32(args[0]);
                            //var acquirerFileid = Convert.ToInt32(args[1]);
                            Console.WriteLine(item.InfoFile.Name);

                            //var processedDate = DateTime.UtcNow;

                            #region import

                            //var storageFile = new StorageFile().Download(new AcquirerFile().BlobUri, "");

                            var text = item.Text; //Encoding.Default.GetString(storageFile);

                            var typeFile = globalEdi.GetFileType(text);

                            var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);

                            var fileDecoded = globalEdi.DecodeFileNew(typeFile, "", reader);

                            fileDecoded.Import(db,Importer, 8382);

                            //batchFile.Imported = true;
                            //batchFile.ImportedDate = processedDate;

                            db.SaveChanges();

                            #endregion

                            transaction.Commit();
                        //}
                        //catch (System.Exception ex)
                        //{
                        //    transaction.Rollback();

                        //    Console.WriteLine(ex.Message);

                        //    if (ex.InnerException != null)
                        //    {
                        //        Console.WriteLine(ex.InnerException.Message);
                        //    }

                        //    Console.Read();
                        //}
                    }
                }

                //if (!files.Any())
                //{
                //    SlackNotif.PostMessage(":warning: Não foi listados arquivos para importação.", channel: "#serviços");

                //    return;
                //}

                //var batch = batchService.CreateBatch(Convert.ToInt32(Importer.AcquirerId), files, Importer.Acquirers.Name, Importer.ImporterId, Importer.VanAcquirer.VanId);

                //if (batch == null)
                //{
                //    SlackNotif.PostMessage(":warning: batch não inserido.", channel: "#serviços");

                //    return;
                //}

                //var endAt = DateTime.UtcNow;

                //bus.SendToBus(batch.BatchId, "global-batch");

                //ImporterService.WriteHistory(Importer.ImporterId, files.Count, startAt, endAt, Convert.ToInt32(batch.TotalBytes));

                //SlackNotif.PostMessage($":white_check_mark: Arquivos importados com sucesso. Total de arquivos: {files.Count:D5}. Importado em {(endAt - startAt):g}. Total MB {ByteArrayCompressionUtility.SizeSuffix(Convert.ToInt64(batch.TotalBytes), 2) }", channel: "#serviços");

                //SystemFileService.DeleteAll(files);
            //}
            //catch (System.Exception ex)
            //{
            //    Console.WriteLine(ex.Message);

            //    if (ex.InnerException != null)
            //    {
            //        Console.WriteLine(ex.InnerException.Message);
            //    }

            //    Console.Read();
            //}
        }
    }
}

