using System;
using System.Text.RegularExpressions;
using BaseReader.Edi;

namespace AdiqReader
{
    [LineIdentifier(0, 2, 1012, "ADIQ SOLUCOES PAGAMENTOS S.A", "001.7e")]
    public class AdiqEdi : EdiFile, IEdiAcquirer
    {
        public AdiqEdi()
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
