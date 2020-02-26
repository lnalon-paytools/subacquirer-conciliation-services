using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Edi;

namespace BaseReader.File
{
    public static class SystemFileService
    {
        public static void DeleteAll(List<EdiFileText> files)
        {
            foreach (var item in files)
            {
                System.IO.File.Delete(item.InfoFile.FullName);
            }
        }
    }
}
