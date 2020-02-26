using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Services;
using BaseReader.Storage;
using BaseReader.Ultility;

namespace BaseReader.Batch
{
    public class BatchService : BaseService
    {
        //public Context.Batch CreateBatch(int acquirerId, List<EdiFileText> files, string acquirerName, int importerId, int vanId)
        //{
        //    using (var transaction = Db.Database.BeginTransaction())
        //    {
        //        try
        //        {

        //            var storageFile = new StorageFile();
        //            var insertList = new List<AcquirerFile>();

        //            foreach (var item in files)
        //            {
        //                var bytes = item.Bytes;
        //                var fileGzip = bytes.Compress();

        //                var file = new AcquirerFile
        //                {
        //                    AcquirerId = acquirerId,
        //                    BytesLenght = bytes.Length,
        //                    GzipLenght = fileGzip.Length,
        //                    Imported = false,
        //                    Name = item.InfoFile.Name,
        //                    BlobUri = "",
        //                    RegistrationDate = DateTime.UtcNow,
        //                    UpdateDate = DateTime.UtcNow,
        //                    VanId = vanId,
        //                    BatchFiles = new List<BatchFiles>
        //                    {
        //                        new BatchFiles()
        //                        {
        //                            Imported = false,
        //                            BatchId = batch.BatchId,    
        //                        }
        //                    }
        //                };

        //                batch.TotalBytes += bytes.Length;

        //                Console.WriteLine(item.InfoFile.Name);

        //                // Upload to storage.
        //                file.BlobUri = storageFile.UploadToStorage(bytes, file.Name, "text/plain", acquirerName);

        //                // Salva o aruqivo.
        //                insertList.Add(file);   
        //            }

        //            batch.QtyFiles = files.Count;

        //            Db.AcquirerFile.AddRange(insertList); 

        //            Db.Batch.Add(batch);
        //            Db.SaveChanges();

        //            transaction.Commit();

        //            return batch;
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();

        //            throw new Exception(ex.Message, ex);
        //        }
        //    }
        //}
    }
}
