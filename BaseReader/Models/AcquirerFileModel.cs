using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Models
{
    public class AcquirerFileModel
    {
        public string BlobUri { get; set; }
        public int QtdRecords { get; set; }
        public string FileName { get; set; }
        public DateTime Date { get; set; }
        public int VanId { get; set; }
        public string Sequence { get; set; }
        public string FileVersion { get; set; }
        public int AcquirerId { get; set; }
        public string AcquirerName { get; set; }
        public string ContentType { get; set; }
        public string TypeFile { get; set; }
    }
}
