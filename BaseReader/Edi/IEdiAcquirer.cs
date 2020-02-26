using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public interface IEdiAcquirer
    {
        string GetFileType(string fileText);
    }
}
