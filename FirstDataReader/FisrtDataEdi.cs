using BaseReader.Edi;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BaseReader.Context;

namespace FirstDataReader
{
    /// <summary>
    /// O arquivo EDI fornece informações detalhadas, como valores brutos e líquidos, taxas aplicadas e descontos das transações efetuadas com cartões de débito e crédito, antecipações, cancelamentos e chargebacks.
    /// </summary>
    [LineIdentifier(0, 3, "FD do Brasil Processamento de Dados Ltda", "Movimentação de Vendas|Movimentação Financeira")]
    public class FisrtDataEdi : EdiFile, IEdiAcquirer
    {
        public FisrtDataEdi()
        {

        }

        public AcquirerReaderFile GetReaderFile(EdiFileText ediFileText)
        {
            var typeFile = GetFileType(ediFileText.Text);
            var atribute = GetFileTypeAttribute(typeFile);

            var reader = new StreamReader(new MemoryStream(ediFileText.Bytes), Encoding.UTF8);

            var fileDecoded = DecodeFileNew(typeFile, "", reader);

            return new AcquirerReaderFile()
            {
                FileType = atribute,
                TypeFile = fileDecoded,
                EdiFileText = ediFileText
            };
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
