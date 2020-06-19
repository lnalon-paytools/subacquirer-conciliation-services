using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CieloReader.Lines;
using System.IO;
using System.Text.RegularExpressions;
using BaseReader.Edi;

namespace CieloReader
{
    [LineIdentifier(0, 1,1, "CIELO08|CIELO03|CIELO01|CIELO04|CIELO05|CIELO06|CIELO07|CIELO10", "8|3|1|4|5|6|7|10")]
    //[LineIdentifier(0, 1, "CIELO", "CIELO08|CIELO03|CIELO01|CIELO04|CIELO05|CIELO06|CIELO07")]
    public class CieloEdi : EdiFile, IEdiAcquirer
    {
        private readonly string _cieloFiles = "CIELO08|CIELO03|CIELO01|CIELO04|CIELO05|CIELO06|CIELO07";
        private readonly string _cieloFilesNumber = "8|3|1|4|5|6|7";

        private readonly string _ediDirectoryName;

        public CieloEdi()
        {
            var appSet = System.Configuration.ConfigurationManager.AppSettings["pathCieloFile"];

            _ediDirectoryName = appSet;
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

            return matchFile.Value;
        }
    }
}
