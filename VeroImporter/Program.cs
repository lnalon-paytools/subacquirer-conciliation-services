using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Batch;
using BaseReader.Bus;
using BaseReader.Importer;
using Renci.SshNet;
using VeroReader;

namespace VeroImporter
{
    internal class Program : BaseImporterProgram
    {
        private static void Main(string[] args)
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var startAt = DateTime.UtcNow;

            var ediAdiq = new VeroEdi();
            var baseDb = new BaseReader.Context.new_conciliationEntities();

            Console.WriteLine("ADIQ - IMPORT");

            var vanAcquirer = baseDb.VanAcquirer.Include("Acquirer").Include("Van").FirstOrDefault(v => v.VanAcquirerId == 3);

            if (vanAcquirer != null)
            {
                Console.WriteLine(vanAcquirer.Path);
                Console.WriteLine(vanAcquirer.Acquirer.Name);
                Console.WriteLine(vanAcquirer.Van.Name);

                var listEdiConnect = baseDb.AcquirerAffiliationEdi.Where(d => d.VanAcquirer.VanAcquirerId == vanAcquirer.VanAcquirerId && d.TransferTypeId == 1 && d.AcquirerAffiliation.Active == true).ToList();

                foreach (var item in listEdiConnect)
                {
                    if (true)
                    {
                        try
                        {
                            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == item.CompanyId);

                            var adiqSFtp = new AdiqSFtp(item.User, item.Pass);

                            Console.WriteLine(item.CompanyId);
                            Console.WriteLine(item.Code);
                            Console.WriteLine(dataBase.Name);

                            var file = adiqSFtp.DownloadSftpFile(item.VanAcquirer.Path);
                            //var file = adiqSFtp.DownloadSftpFileDays(item.VanAcquirer.Path);

                            Console.WriteLine(file);
                        }
                        catch (Exception ex)
                        {
                            //TODO: Gravar erro
                        }
                    }
                }

                var files = ediAdiq.ListFiles(vanAcquirer.Path);

                Console.WriteLine(files.Count);

                foreach (var item in files)
                {
                    ediAdiq = new VeroEdi();

                    Console.WriteLine(item.InfoFile.Name);

                    //var processedDate = DateTime.UtcNow;
                    //var storageFile = new StorageFile().Download(new AcquirerFile().BlobUri, "");

                    var text = item.Text; //Encoding.Default.GetString(storageFile);

                    var typeFile = ediAdiq.GetFileType(text);

                    if (!string.IsNullOrEmpty(typeFile))
                    {
                        var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);

                        var fileDecoded = ediAdiq.DecodeFileNew(typeFile, item.InfoFile.Name, reader);

                        fileDecoded.Import(baseDb);

                        
                    }

                    File.Move(item.InfoFile.FullName, Path.Combine(@"C:\Vero\processed", item.InfoFile.Name));
                }
            }
        }
    }

    public class AdiqSFtp
    {
        private const string Host = "apgsa.sytes.net";
        private readonly string _username;
        private readonly string _password;

        public AdiqSFtp(string username, string password)
        {
            _username = username;
            _password = password;
        }

        public string DownloadSftpFile(string tempDirectory)
        {
            var file = "";

            using (var client = new SftpClient(Host, 22, _username, _password))
            {
                var pathRemote = $"/Outbound";

                client.Connect();
                client.ChangeDirectory(pathRemote);

                var files = client.ListDirectory(pathRemote);
                // fileWriteTime = files.Where(f => f.Name.Contains(".TXT")).OrderByDescending(r => r.LastWriteTime).FirstOrDefault();

                //if (fileWriteTime != null)
                {
                    //var fname = fileWriteTime.Name;
                    //var ext = fname.Substring(fname.Length - 4, 4);

                    //if (ext == ".TXT")
                    //{
                    foreach (var item in files)
                    {
                        if (item.IsDirectory == false)
                        {
                            using (Stream file1 = File.OpenWrite(Path.Combine(tempDirectory, item.Name)))
                            {
                                client.DownloadFile(Path.Combine(pathRemote, item.Name), file1);

                                file = Path.Combine(tempDirectory, item.Name);
                            }
                        }
                    }
                    //}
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
                var fileWriteTime = files.OrderByDescending(r => r.LastWriteTime).ToList().ToList();

                if (fileWriteTime.Count() > 0)
                {
                    foreach (var item in fileWriteTime)
                    {
                        var fname = item.Name;
                        var ext = fname.Substring(fname.Length - 4, 4);

                        //if (ext == ".TXT")
                        //{
                        using (Stream file1 = File.OpenWrite(Path.Combine(tempDirectory, fname)))
                        {
                            client.DownloadFile(Path.Combine(pathRemote, fname), file1);

                            file = Path.Combine(tempDirectory, fname);
                        }
                        //}
                    }
                }
            }

            return file;
        }
    }

}
