using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Bus;
using CieloReader;
//using RollbarDotNet;
using BaseReader.Importer;
using BaseReader.Batch;
using Renci.SshNet;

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
            var threadProcess = new List<ThreadProcess>();
            var erroTry = false;
            var path = @"C:\sftp\cielo\inbound\";
            //var path = @" C:\Users\lchiaquetti\Desktop\7146";
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            if (!Directory.Exists($@"{path}\processed_Bcpag"))
                Directory.CreateDirectory($@"{path}\processed_Bcpag");



            var startAt = DateTime.UtcNow;
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            //try
            //{

            var cielo = new CieloSFtp("CIEL.1009651", "1457#$!A199", 22512);

            while (true)
            {
                var file = cielo.DownloadSftpFile(path);

                if (file == "Erro ao conectar no ftp")
                {
                    Console.Write(file);
                    System.Threading.Thread.Sleep(30000);
                    continue;
                }

                var files = ediGlobal.ListFiles(path);

                foreach (var item in files)
                {

                    Console.WriteLine($"\n {item.InfoFile.Name}\n");

                    var fileNameSplit = item.InfoFile.Name.Split('_').ToList()[1];

                    #region import

                    var text = item.Text; //Encoding.Default.GetString(storageFile);

                    var typeFile = globalEdi.GetFileType(text);

                    var reader = new StreamReader(new MemoryStream(item.Bytes), Encoding.UTF8);

                    BaseReader.Edi.ITypeFile fileDecoded = null;



                    #endregion

                    switch (fileNameSplit)
                    {
                        case "CIELO03":

                            Console.WriteLine($"\nDecodificando arquivo...");
                            fileDecoded = globalEdi.DecodeFileNew(typeFile, "", reader);

                            var process1 = new ThreadProcess(fileDecoded, fileNameSplit, "3540e48a-4f49-4178-a49c-24bf9ecda3d8", false);
                            
                            threadProcess.Add(process1);

                            Console.WriteLine($"\nAguarde...");

                            while (threadProcess.Any(x => x.Running))
                            {


                            }
                            erroTry = threadProcess.Select(x => x.ErrorTry).FirstOrDefault();
                            threadProcess.Remove(process1);

                            break;

                        case "CIELO04":

                            Console.WriteLine($"\nDecodificando arquivo...");
                            fileDecoded = globalEdi.DecodeFileNew(typeFile, "", reader);

                            var process2 = new ThreadProcess(fileDecoded, fileNameSplit, "3540e48a-4f49-4178-a49c-24bf9ecda3d8", false);

                            threadProcess.Add(process2);

                            Console.WriteLine($"\nAguarde...");

                            while (threadProcess.Any(x => x.Running))
                            {


                            }
                            erroTry = threadProcess.Select(x => x.ErrorTry).FirstOrDefault();
                            threadProcess.Remove(process2);

                            break;

                    }

                    var move = Path.Combine(path, "processed_Bcpag");
                    if (!Directory.Exists(move))
                        Directory.CreateDirectory(move);

                    string toMove = item.InfoFile.Name;
                    int count = 0;
                    while (File.Exists(Path.Combine(move, toMove)))
                    {
                        if (count == 0)
                            toMove = $"{toMove} - Copia";
                        else
                            toMove = $"{toMove} - Copia ({count})";

                        count++;

                    }

                    if(!erroTry)
                    File.Move(item.InfoFile.FullName, Path.Combine(move, toMove));
                }

                if (files.Count == 0)
                    Console.WriteLine($"\nNenhum arquivo encontrado no diretorio: {path}");


                Console.WriteLine($"\nAguarde, proxima execução as: {DateTime.Now.AddMilliseconds(60000)}");
                System.Threading.Thread.Sleep(60000);
            }
        }


        public class CieloSFtp
        {
            private const string Host = "canaledi.cielo.com.br";
            private readonly string _username;
            private readonly string _password;
            private readonly int _port;

            public CieloSFtp(string username, string password, int port)
            {
                _username = username;
                _password = password;
                _port = port;
            }

            public string DownloadSftpFile(string tempDirectory)
            {
                try
                {


                    var file = "";

                    using (var client = new SftpClient(Host, _port, _username, _password))
                    {
                        var pathRemote = $"/MB2767845192/Inbox";

                        client.Connect();

                        var files = client.ListDirectory(pathRemote);
                        var today = DateTime.Now.Date.AddDays(-3);
                        var filesWriteTime = files.Where(f => f.Name.Contains("CIELO") /*&& f.LastWriteTime> today*/).OrderByDescending(r => r.LastWriteTime).ToList();

                        foreach (var fileWriteTime in filesWriteTime)
                        {
                            var fname = fileWriteTime.Name;

                            if (!File.Exists(Path.Combine(tempDirectory, $@"{fname}")) || !File.Exists(Path.Combine(tempDirectory, $@"processed_Bcpag\{fname}")))
                            {
                                var ext = fname.Substring(fname.Length - 4, 4);


                                using (Stream file1 = File.OpenWrite(Path.Combine(tempDirectory, fname)))
                                {
                                    client.DownloadFile(Path.Combine(pathRemote, fname), file1);

                                    file = Path.Combine(tempDirectory, fname);
                                }
                            }
                            else
                            {

                            }

                        }
                    }

                    return file;
                }
                catch (Exception ec)
                {


                    return "Erro ao conectar no ftp";

                }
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
                    var fileWriteTime = files.Where(f => f.Name.Contains("CIELO")).OrderByDescending(r => r.LastWriteTime).ToList().Take(2).ToList();

                    if (fileWriteTime.Count() > 0)
                    {
                        foreach (var item in fileWriteTime)
                        {
                            var fname = item.Name;
                            var ext = fname.Substring(fname.Length - 4, 4);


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
        }
    }
}

