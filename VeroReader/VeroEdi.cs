using System;
using System.Text.RegularExpressions;
using BaseReader.Edi;

namespace VeroReader
{
    [LineIdentifier(0, 2, 8, "BANRISUL", "BJRVCM8")]
    public class VeroEdi : EdiFile, IEdiAcquirer
    {
        public VeroEdi()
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
