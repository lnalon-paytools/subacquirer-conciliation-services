using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public class AcquirerReaderFile
    {
        public FileTypeAttribute FileType { get; set; }
        public ITypeFile TypeFile { get; set; }
        public EdiFileText EdiFileText { get; set; }
        public int FileId { get; set; }
    }
}
