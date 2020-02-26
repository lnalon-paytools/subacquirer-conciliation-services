using BaseReader.Edi;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace RedeReader
{
    [LineIdentifier(0, 3, 13, "REDE", "EEVC|EEVD|EEFI")]
    public class RedeEdi : EdiFile, IEdiAcquirer
    {
        public RedeEdi()
        {

        }

        public override string GetFileType(string fileText)
        {
            var matchFileType = new Regex(EdiMaster.Name);
            var matchFileNumber = new Regex(EdiMaster.FileNumbers);

            var matchFile = matchFileType.Match(fileText);

            if (string.IsNullOrEmpty(matchFile.Value))
            {
                //throw new Exception($"{EdiMaster.Name} not found in file.");
            }

            var matchNumber = matchFileNumber.Match(fileText);

            if (string.IsNullOrEmpty(matchNumber.Value))
            {
                //throw new Exception($"{EdiMaster.FileNumbers} not found in file.");
            }

            return matchNumber.Value;
        }
    }
}
