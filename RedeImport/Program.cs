using BaseReader.Batch;
using BaseReader.Bus;
using RedeReader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedeImport
{
    class Program
    {
        static void Main(string[] args)
        {

            var bus = new BusHelper();
            var ediGlobal = new RedeEdi();
            var batchService = new BatchService();
            var globalEdi = new RedeEdi();
            var db = new BaseReader.Context.new_conciliationEntities();

            var startAt = DateTime.UtcNow;

            var path= @"C:\REDE";

            //try
            //{
            var files = ediGlobal.ListFiles(path, "UAI*");

            foreach (var item in files)
            {
                //using (var transaction = db.Database.BeginTransaction())
                //{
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

                    if (!string.IsNullOrEmpty(typeFile))
                    {
                        var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);

                        var fileDecoded = globalEdi.DecodeFileNew(typeFile, "", reader);

                        if (fileDecoded != null)
                        {
                            fileDecoded.Import(db);

                            //batchFile.Imported = true;
                            //batchFile.ImportedDate = processedDate;

                            db.SaveChanges(); 
                        }
                    }

                    #endregion

                    //transaction.Commit();

                    var move = Path.Combine(path, "processed_uai");
                    File.Move(item.InfoFile.FullName, Path.Combine(move, item.InfoFile.Name));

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
                //}
            }
        }
    }
}
