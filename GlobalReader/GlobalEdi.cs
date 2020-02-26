using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BaseReader.Edi;

namespace GlobalReader
{
    [LineIdentifier(0, 2, 1013, "GLOBAL PAYMENTS", "001.7e")]
    public class GlobalEdi : EdiFile, IEdiAcquirer
    {
        public GlobalEdi()
        {
            
        }

        public override string GetFileType(string fileText)
        {
            var matchFileType = new Regex(EdiMaster.Name);
            var matchFileNumber = new Regex(EdiMaster.FileNumbers);

            var matchFile = matchFileType.Match(fileText);

            if (string.IsNullOrEmpty(matchFile.Value))
            {
                throw new Exception($"{EdiMaster.Name} not found in file.");
            }

            var matchNumber = matchFileNumber.Match(fileText);

            if (string.IsNullOrEmpty(matchNumber.Value))
            {
                throw new Exception($"{EdiMaster.FileNumbers} not found in file.");
            }

            return matchNumber.Value;
        }
    }
}
