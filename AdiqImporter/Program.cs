using System;
using System.IO;
using System.Linq;
using System.Text;
using AdiqReader;
using BaseReader.Importer;
using Renci.SshNet;
using Exception = System.Exception;


namespace AdiqImporter
{
    internal class Program : BaseImporterProgram
    {
        private static void Main(string[] args)
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("5817;101-brcash", "5842088f-3223-16b1-ffe9-95b540341b4a");

            var startAt = DateTime.UtcNow;

            var ediAdiq = new AdiqEdi();
            var baseDb = new BaseReader.Context.new_conciliationEntities();

                string hostName = System.Net.Dns.GetHostName();
            Console.WriteLine($"ADIQ - IMPORT - {hostName} ");

            var vanAcquirer = baseDb.VanAcquirer.Include("Acquirer").Include("Van").FirstOrDefault(v => v.VanAcquirerId == 1);

            if (vanAcquirer != null)
            {
                Console.WriteLine(vanAcquirer.Path);
                Console.WriteLine(vanAcquirer.Acquirer.Name);
                Console.WriteLine(vanAcquirer.Van.Name);

                var listEdiConnect = baseDb.AcquirerAffiliationEdi.Where(d => d.VanAcquirer.VanAcquirerId == vanAcquirer.VanAcquirerId && d.TransferTypeId == 1 && d.AcquirerAffiliation.Active == true).ToList();

                foreach (var item in listEdiConnect)
                {
                    if (hostName.Contains("bcpag-edi"))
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

                vanAcquirer.Path = "C://SERVICES//ADIQ";

                var files = ediAdiq.ListFiles(vanAcquirer.Path);

                foreach (var item in files)
                {
                    try
                    {

                    
                    ediAdiq = new AdiqEdi();

                    Console.WriteLine(item.InfoFile.Name);

                    //var processedDate = DateTime.UtcNow;
                    //var storageFile = new StorageFile().Download(new AcquirerFile().BlobUri, "");

                    var text = item.Text; //Encoding.Default.GetString(storageFile);

                    var typeFile = ediAdiq.GetFileType(text);

                    var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);
                    var fileDecoded = ediAdiq.DecodeFileNew(typeFile, item.InfoFile.Name, reader);
                        
                    fileDecoded.Import(baseDb);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Erro ao ler arquivo");
                    }

                }
            }
        }
    }
}

public class AdiqSFtp
{
    private const string Host = "ftp.adiq.com.br";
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
            var fileWriteTime = files.Where(f => f.Name.Contains(".TXT")).OrderByDescending(r => r.LastWriteTime).FirstOrDefault();

            if (fileWriteTime != null)
            {
                var fname = fileWriteTime.Name;
                var ext = fname.Substring(fname.Length - 4, 4);

                if (ext == ".TXT")
                {
                    if (File.Exists(Path.Combine(tempDirectory, fname)))
                    {
                        Console.WriteLine("Arquivo já existe");
                        return Path.Combine(tempDirectory, fname); 
                    }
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

