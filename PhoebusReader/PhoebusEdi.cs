using System;
using System.Text.RegularExpressions;
using BaseReader.Edi;

namespace PhoebusReader
{
    [LineIdentifier(0, 3, "PHOEBUS", "AT1.2")]
    public class PhoebusEdi : EdiFile, IEdiAcquirer
    {
        public PhoebusEdi()
        {
            
        }

        public override string GetFileType(string fileText)
        {
            //var matchFileType = new Regex(EdiMaster.Name);
            var matchFileNumber = new Regex(EdiMaster.FileNumbers);

            //var matchFile = matchFileType.Match(fileText);

            //if (string.IsNullOrEmpty(matchFile.Value))
            //{
            //    throw new Exception($"{EdiMaster.Name} not found in file.");
            //}

            var matchNumber = matchFileNumber.Match(fileText);

            if (string.IsNullOrEmpty(matchNumber.Value))
            {
                throw new Exception($"{EdiMaster.FileNumbers} not found in file.");
            }

            return matchNumber.Value;
        }
    }
}
