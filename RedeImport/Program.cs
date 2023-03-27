using RedeReader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RedeImport
{
    class Program
    {
        static void Main(string[] args)
        {

            var ediGlobal = new RedeEdi();
            var globalEdi = new RedeEdi();
            var db = new BaseReader.Context.new_conciliationEntities();

            var startAt = DateTime.UtcNow;

            var path = @"C:\REDE";
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            //try
            //{
            var files = ediGlobal.ListFiles(path, "BRA*");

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

                    var fileDecoded = globalEdi.DecodeFileNew(typeFile, item.InfoFile.Name, reader);

                    if (fileDecoded != null)
                    {
                        fileDecoded.Import(db);
                    }
                }

                #endregion

                //transaction.Commit();

                var move = Path.Combine(path, "processed");
                if (!Directory.Exists(move))
                    Directory.CreateDirectory(move);

                int count = 1;
                var movePath = Path.Combine(move, item.InfoFile.Name).Replace(".TXT", "");
                var movePathNew = $"{movePath}.txt";
                while (File.Exists(movePathNew))
                {
                    movePathNew = $"{movePath}_{count++}.txt";
                }


                File.Move(item.InfoFile.FullName, movePathNew);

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
