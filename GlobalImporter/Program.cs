using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Batch;
using BaseReader.Bus;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.File;
using BaseReader.Importer;
using BaseReader.Models;
using BaseReader.Notification;
using BaseReader.Services;
using BaseReader.Storage;
using BaseReader.Ultility;
using GlobalReader;
using Renci.SshNet;
using RollbarDotNet;
using Exception = System.Exception;

namespace GlobalImporter
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var startAt = DateTime.UtcNow;

            var ediAdiq = new GlobalEdi();
            var baseDb = new BaseReader.Context.new_conciliationEntities();

            Console.WriteLine("GLOBAL - IMPORT");

            var vanAcquirer = baseDb.VanAcquirer.Include("Acquirer").Include("Van").FirstOrDefault(v => v.VanAcquirerId == 2);

            if (vanAcquirer != null)
            {
                Console.WriteLine(vanAcquirer.Path);
                Console.WriteLine(vanAcquirer.Acquirer.Name);
                Console.WriteLine(vanAcquirer.Van.Name);

                var listEdiConnect = baseDb.AcquirerAffiliationEdi.Where(d => d.VanAcquirer.VanAcquirerId == vanAcquirer.VanAcquirerId && d.TransferTypeId == 1 && d.AcquirerAffiliation.Active == true).ToList();

                //foreach (var item in listEdiConnect)
                //{
                //    if (!string.IsNullOrEmpty(item.User) && !string.IsNullOrEmpty(item.Pass))
                //    {
                //        try
                //        {
                //            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == item.CompanyId);

                //            var adiqSFtp = new AdiqSFtp(item.User, item.Pass, item.CompanyId);

                //            Console.WriteLine(item.CompanyId);
                //            Console.WriteLine(item.Code);
                //            Console.WriteLine(dataBase.Name);

                //            var file = adiqSFtp.DownloadSftpFile(item.VanAcquirer.Path);
                //            //var file = adiqSFtp.DownloadSftpFileDays(item.VanAcquirer.Path);

                //            Console.WriteLine(file);
                //        }
                //        catch (Exception ex)
                //        {
                //            Console.WriteLine(ex.Message);
                //            //Console.Read();
                //        }
                //    }
                //}

                var files = ediAdiq.ListFiles(vanAcquirer.Path);

                foreach (var item in files)
                {
                    ediAdiq = new GlobalEdi();

                    Console.WriteLine(item.InfoFile.Name);

                    //var processedDate = DateTime.UtcNow;
                    //var storageFile = new StorageFile().Download(new AcquirerFile().BlobUri, "");

                    var text = item.Text; //Encoding.Default.GetString(storageFile);

                    var typeFile = ediAdiq.GetFileType(text);

                    var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);

                    var fileDecoded = ediAdiq.DecodeFileNew(typeFile, item.InfoFile.Name, reader);

                    fileDecoded.Import(baseDb);
                }
            }
        }
    }

    public class AdiqSFtp
    {
        private  string Host = "";
        private int port = 22;
        private string path = $"/outbound";
        private readonly string _username;
        private readonly string _password;

        public AdiqSFtp(string username, string password,string company)
        {
            switch (company)
            {
                case "071cdadb-c4dc-4eba-ba3d-f4a6a63f1275"://akirede
                    Host = "13.64.65.181";
                    break;
                case "62a6542a-7d4c-488e-bce7-29511536f1a1"://zignet
                    Host = "sftp.zignet.com.br";
                    port = 2200;
                    break;
                case "f2a4bf93-2e67-4190-905a-a623408617ea"://pagtudoazul
                    Host = "34.218.198.235";
                    //path = "/aws_nyata/outbound";
                    break;
            }

            _username = username;
            _password = password;
        }

        public string DownloadSftpFile(string tempDirectory)
        {
            var file = "";

            using (var client = new SftpClient(Host, port, _username, _password))
            {
                var pathRemote = path;

                client.Connect();
                client.ChangeDirectory(pathRemote);

                var files = client.ListDirectory(pathRemote);
                var fileWriteTime = files.Where(f => f.Name.Contains(".TXT")).OrderByDescending(r => r.LastWriteTime).FirstOrDefault();

                if (fileWriteTime != null)
                {
                    var fname = fileWriteTime.Name;
                    var ext = fname.Substring(fname.Length - 4, 4);

                    if (ext == ".TXT")
                    {
                        using (Stream file1 = File.OpenWrite(Path.Combine(tempDirectory, fname)))
                        {
                            client.DownloadFile(Path.Combine(pathRemote, fname), file1);

                            file = Path.Combine(tempDirectory, fname);
                        }
                    }
                }
            }

            return file;
        }

        public string DownloadSftpFileDays(string tempDirectory)
        {
            var file = "";

            using (var client = new SftpClient(Host, 22, _username, _password))
            {
                var pathRemote = $"/Outbound";

                client.Connect();
                client.ChangeDirectory(pathRemote);

                var files = client.ListDirectory(pathRemote);
                var fileWriteTime = files.Where(f => f.Name.Contains(".TXT")).OrderByDescending(r => r.LastWriteTime).ToList().Take(2).ToList();

                if (fileWriteTime.Count() > 0)
                {
                    foreach (var item in fileWriteTime)
                    {
                        var fname = item.Name;
                        var ext = fname.Substring(fname.Length - 4, 4);

                        if (ext == ".TXT")
                        {
                            using (Stream file1 = File.OpenWrite(Path.Combine(tempDirectory, fname)))
                            {
                                client.DownloadFile(Path.Combine(pathRemote, fname), file1);

                                file = Path.Combine(tempDirectory, fname);
                            }
                        }
                    }
                }
            }

            return file;
        }
    }
}
