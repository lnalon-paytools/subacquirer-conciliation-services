using BaseReader.EDI;
using BaseReader.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public abstract class EdiFile
    {
        private readonly Assembly _assembly;

        public ITypeFile File { get; set; }

        public LineIdentifierAttribute EdiMaster { get; set; }

        public List<RecordEdi> Lines = new List<RecordEdi>();

        public string EdiDirectoryName;

        protected EdiFile()
        {
            _assembly = this.GetType().Assembly;

            EdiMaster = GetEdiMaster();
        }

        public List<EdiFileText> ListFiles(string path)
        {
            var textList = new List<EdiFileText>();

            EdiDirectoryName = path;

            var files = Directory.GetFiles(EdiDirectoryName, "*", SearchOption.TopDirectoryOnly);

            foreach (var file in files)
            {
                //var enco = Encoding.GetEncoding()

                var textFile = System.IO.File.ReadAllText(file, Encoding.Default);
                var bytes = System.IO.File.ReadAllBytes(file);

                //var teste = System.IO.File.ReadAllText(file, Encoding.Default);

                var ediFileText = new EdiFileText
                {
                    Text = textFile,
                    Bytes = bytes,
                    InfoFile = new FileInfo(file),
                    FileType = GetInterntifierType(textFile)
                };

                textList.Add(ediFileText);
            }

            return textList;
        }

        public List<EdiFileText> ListFiles(string path,string filter)
        {
            var textList = new List<EdiFileText>();

            EdiDirectoryName = path;

            var files = Directory.GetFiles(EdiDirectoryName, filter, SearchOption.TopDirectoryOnly);

            foreach (var file in files)
            {
                //var enco = Encoding.GetEncoding()

                var textFile = System.IO.File.ReadAllText(file, Encoding.Default);
                var bytes = System.IO.File.ReadAllBytes(file);

                //var teste = System.IO.File.ReadAllText(file, Encoding.Default);

                var ediFileText = new EdiFileText
                {
                    Text = textFile,
                    Bytes = bytes,
                    InfoFile = new FileInfo(file),
                    FileType = GetInterntifierType(textFile)
                };

                textList.Add(ediFileText);
            }

            return textList;
        }

        public EdiFileText GetText(string fileName)
        {
            var textFile = System.IO.File.ReadAllText(fileName, Encoding.UTF8);

            var ediFileText = new EdiFileText
            {
                Text = textFile,
                InfoFile = new FileInfo(fileName),
                FileType = this.GetInterntifierType(textFile)
            };

            return ediFileText;
        }

        /// <summary>
        /// Busca o atributo master da classe EDi para saber qual a posição que identifica o tipo da linha.
        /// </summary>
        /// <returns></returns>
        private LineIdentifierAttribute GetEdiMaster()
        {
            var teste = _assembly.GetTypes();
            var allClasses = _assembly.GetTypes().Where(a => a.IsClass && a.Namespace != null && a.CustomAttributes.Any(b => b.AttributeType == typeof(LineIdentifierAttribute))).ToList();

            foreach (var itemClass in allClasses)
            {
                var attributes = itemClass.GetCustomAttributes(true);

                foreach (var attribute in attributes)
                {
                    var da = attribute as LineIdentifierAttribute;

                    return da;
                }

            }

            return null;
        }

        /// <summary>
        /// Busca o arquivo EDI baseado no tipo de aruqivo do assembly atual.
        /// </summary>
        /// <param name="fileType"></param>
        /// <returns></returns>
        public virtual Type GetFile(string fileType)
        {
            var allClasses = _assembly.GetTypes().Where(a => a.IsClass && a.Namespace != null && a.CustomAttributes.Any(b => b.AttributeType == typeof(FileTypeAttribute))).ToList();

            foreach (var itemClass in allClasses)
            {
                var attributes = itemClass.GetCustomAttributes(true);

                if (attributes.OfType<FileTypeAttribute>().Any(da => da.Id == fileType))
                {
                    return itemClass;
                }
            }

            return null;
        }

        
        /// <summary>
        /// Busca o arquivo EDI baseado no tipo de aruqivo do assembly atual.
        /// </summary>
        /// <param name="fileType"></param>
        /// <returns></returns>
        public virtual FileTypeAttribute GetFileTypeAttribute(string fileType)
        {
            var allClasses = _assembly.GetTypes().Where(a => a.IsClass && a.Namespace != null && a.CustomAttributes.Any(b => b.AttributeType == typeof(FileTypeAttribute))).ToList();

            foreach (var itemClass in allClasses)
            {
                var attributes = itemClass.GetCustomAttributes(true);

                if (attributes.OfType<FileTypeAttribute>().Any(da => da.Id == fileType))
                {
                    var attributesv = attributes.FirstOrDefault();

                    return attributesv as FileTypeAttribute;
                }
            }

            return null;
        }

        /// <summary>
        /// Busca a linha a ser decodificada, baseado no assembly atual.
        /// </summary>
        /// <param name="lineType"></param>
        /// <returns></returns>
        public Type GetLine(string lineType)
        {
            var allClasses = _assembly.GetTypes().Where(a => a.IsClass && a.Namespace != null && a.CustomAttributes.Any(b => b.AttributeType == typeof(LineTypeAttribute))).ToList();

            foreach (var itemClass in allClasses)
            {
                var attributes = itemClass.GetCustomAttributes(true);

                if (attributes.OfType<LineTypeAttribute>().Any(da => da.Id == lineType))
                {
                    return itemClass;
                }
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="textFile"></param>
        /// <returns></returns>
        private string GetInterntifierType(string textFile)
        {
            var typeFile = textFile.Substring(this.EdiMaster.PositionIdentifier, this.EdiMaster.PositonLeght);

            return typeFile;
        }

        public abstract string GetFileType(string fileText);

        /// <summary>
        /// Decodifica um tipo de linha e seu campos.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        protected virtual void DecodeLine(string line, string fileName)
        {
            var type = GetInterntifierType(line);

            var lineType = this.GetLine(type);

            if (lineType == null)
            {
                return;
            }

            var instance = (RecordEdi)Activator.CreateInstance(lineType);
            instance.NameFile = fileName;
            instance.DecodificarLinha(line);
            ;
            Lines.Add(instance);
        }

        /// <summary>
        /// Decodifica um arquivo.
        /// </summary>
        /// <param name="acquirerFileModel"></param>
        /// <param name="srFile"></param>
        /// <returns></returns>
        public ITypeFile DecodeFile(AcquirerFileModel acquirerFileModel, StreamReader srFile)
        {
            var fileType = GetFile(acquirerFileModel.TypeFile);

            var instanceFile = (ITypeFile)Activator.CreateInstance(fileType);

            File = instanceFile;

            ThreadPool.SetMinThreads(20, 20);
            ThreadPool.SetMaxThreads(40, 40);

            Parallel.ForEach(System.IO.File.ReadLines(acquirerFileModel.FileName, Encoding.UTF8), (line, _, lineNumber) =>
             {
                 lock (Lines)
                 {
                     this.DecodeLine(line,"");
                 }

                 Console.WriteLine(lineNumber);
             });

            return instanceFile;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeFile"></param>
        /// <param name="fileName"></param>
        /// <param name="srFile"></param>
        /// <returns></returns>
        public ITypeFile DecodeFileNew(string typeFile, string fileName, StreamReader srFile)
        {
            var lines = new List<string>();

            using (srFile)
            {
                string line;
                while ((line = srFile.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            ThreadPool.SetMinThreads(20, 20);
            ThreadPool.SetMaxThreads(40, 40);

            //try
            //{
            Parallel.ForEach(lines, (line, _, lineNumber) =>
            {
                lock (Lines)
                {
                    Console.WriteLine(lineNumber);
                  this.DecodeLine(line, $"{fileName}");
                }
            });

            //foreach (var line in lines)
            //{
            //    this.DecodeLine(line);
            //}
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

            var fileType = GetFile(typeFile);
           
            var instanceFile = (ITypeFile)Activator.CreateInstance(fileType, this.Lines);

            if (instanceFile==null)
            {
                return null;
            }

            File = instanceFile;

            return instanceFile;
        }
    }
}
