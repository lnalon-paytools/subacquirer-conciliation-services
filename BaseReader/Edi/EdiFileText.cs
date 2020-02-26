using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public class EdiFileText: IEdiFileText
    {
        public string Text { get; set; }

        public byte[] Bytes { get; set; }

        public FileInfo InfoFile { get; set; }

        public string FileType { get; set; }

        public StreamReader Read()
        {
            var srFile = new StreamReader(InfoFile.FullName);

            return srFile;
        }

        public void DecodeFile()
        {
            throw new NotImplementedException();
        }
    }

    public interface IEdiFileText
    {
        void DecodeFile();
    }
}
