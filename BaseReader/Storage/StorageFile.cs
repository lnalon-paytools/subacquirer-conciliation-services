using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Storage
{
    /// <summary>
    /// Responsavel pelo armazenamento de arquivos no blob do azure.
    /// </summary>
    public class StorageFile
    {
        private readonly string _azureConnetionString;

        public StorageFile()
        {
            _azureConnetionString = "DefaultEndpointsProtocol=https;AccountName=veripagconciliation;AccountKey=rCKXTuvxIFLpzuJZTT3yAM818LLu8SklpR+lZJ9nXjQ/O2KNXYEB3Fn6tyI8yRCDQIEdElzkGwhyM7KXC8q73g==;EndpointSuffix=core.windows.net";
        }

        public string UploadToStorage(byte[] fileBin, string fileName, string contentType, string acquirerId)
        {
            var account = CloudStorageAccount.Parse(_azureConnetionString);
            var serviceClient = account.CreateCloudBlobClient();


            var container = serviceClient.GetContainerReference(acquirerId.Replace("_","-").ToLower());

            container.CreateIfNotExistsAsync().Wait();

            var blob = container.GetBlockBlobReference(fileName);

            blob.UploadFromByteArrayAsync(fileBin, 0, fileBin.Length).Wait();

            return blob.Name;
        }

        public byte[] Download(string blobUri, string acquirerId)
        {
            var storageAccount = CloudStorageAccount.Parse(_azureConnetionString);
            var blobClient = storageAccount.CreateCloudBlobClient();

            var container = blobClient.GetContainerReference(acquirerId.Replace("_", "-").ToLower());
            var blob = container.GetBlockBlobReference(blobUri);

            var memStream = new MemoryStream();

            blob.DownloadToStream(memStream);

            var text = memStream.ToArray();

            return text;
        }
    }
}
