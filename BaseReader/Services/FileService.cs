
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Storage;
using BaseReader.Ultility;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Services
{
    /// <summary>
    /// Serviço responsavel pelo armazenamento de arquivos das adquirentes.
    /// </summary>
    public class FileService : BaseService
    {
        private readonly StorageFile _storageFile;

        public FileService()
        {
            _storageFile = new StorageFile();
        }

        /// <summary>
        /// Salva um aruqivo no banco de dados.
        /// </summary>
        /// <param name="acquirerFileModel">File model.</param>
        /// <param name="srFile"></param>
        public AcquirerFile SaveFile(AcquirerFileModel acquirerFileModel, StreamReader srFile)
        {
            var bytes = srFile.CurrentEncoding.GetBytes(srFile.ReadToEnd());

            var fileGzip = bytes.Compress();

            // file.
            var file = new AcquirerFile
            {
                BytesLenght = bytes.Length,
                GzipLenght = fileGzip.Length,
                Imported = false,
                AcquirerId = acquirerFileModel.AcquirerId,
                ImportedDate = null,
                Name = acquirerFileModel.FileName,
                RegistrationDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow,
                ProcessingDate = null,
                VanId = acquirerFileModel.VanId
            };

            file.Name = acquirerFileModel.FileName;
            file.RegistrationDate = DateTime.Now;

            // upload para azure storage.
            file.BlobUri = _storageFile.UploadToStorage(bytes, acquirerFileModel.FileName, "application/text", acquirerFileModel.AcquirerName);

            Db.AcquirerFile.Add(file);
            Db.SaveChanges();

            return file;
        }

        /// <summary>
        /// Verifica se um aruqivo existe pela referencia enviada pela adquirente.
        /// </summary>
        /// <param name="referenceId">Referencia da adquirente.</param>
        /// <returns>Falso se o aruqivo não existe.</returns>
        public bool VerifieFileReference(int referenceId)
        {
            var file = Db.AcquirerFile.FirstOrDefault(f => f.Name == referenceId.ToString());

            return file != null;
        }

        public bool VerifieFileName(string name)
        {
            var file = Db.AcquirerFile.FirstOrDefault(f => f.Name == name);

            return file != null;
        }

        public void ImportFile(int acquirerFileId)
        {
            var date = DateTime.UtcNow;

            var file = Db.AcquirerFile.FirstOrDefault(f => f.FileId == acquirerFileId);

            if (file != null)
            {
                file.ProcessingDate = date;
                file.Imported = true;
                file.ImportedDate = date;

                Db.SaveChanges();
            }
        }


        public AcquirerFile GetAcquirerFile(int acquirerFileId)
        {
            var file = Db.AcquirerFile.FirstOrDefault(f => f.FileId == acquirerFileId);

            return file;
        }

        public void CreateMerchantFile(AcquirerFile acquirerFile)
        {
            var merchantFile = new MerchantFile()
            {
                FileId = acquirerFile.FileId,

            };

            Db.MerchantFile.Add(merchantFile);
            Db.SaveChanges();
        }

        //public WebHookMessage CreateWebHook(List<Sale> sales)
        //{
        //    var webHookMessage = new WebHookMessage()
        //    {
        //        Imported = false,
        //        Send = true,
        //        TotalRecords = sales.Count,
        //        TotalBytes = 0,
        //        SubServiceId = 1, // Sub-adquirente.
        //        HookBatchSales = new List<HookBatchSales>()
        //    };

        //    foreach (var item in sales)
        //    {
        //        webHookMessage.HookBatchSales.Add(new HookBatchSales()
        //        {
        //            Send = true,
        //            SalesId = item.SalesId
        //        });
        //    }

        //    Db.WebHookMessage.Add(webHookMessage);
        //    Db.SaveChanges();

        //    return webHookMessage;
        //}

        public void UnprocessedFiles(int bathFileId)
        {
            var file = new ProcessingFailure
            {
                FileId = bathFileId,
                Date = DateTime.Now,
                Reason = "",
                ReasonCode = "",
                Completed = false
            };

            Db.ProcessingFailure.Add(file);
            Db.SaveChanges();
        }
    }
}
