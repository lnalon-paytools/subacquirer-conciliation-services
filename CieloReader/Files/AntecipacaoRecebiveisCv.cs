using System;
using System.Collections.Generic;
using System.Linq;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.Models;
using CieloReader.Lines;

namespace CieloReader.Files
{
    /// <summary>
    /// Operação de ARV realizada no dia anterior ao envio do arquivo e respectivo detalhe dos ROs e CVs que foram antecipados.
    /// A recuperação do arquivo com a informação de CV estará disponível a partir de 01/01/2014, respeitando o período máximo de recuperação.
    /// Conciliação:Fazer o fluxo de caixa, considerando os valores já recebidos através da antecipação.
    /// </summary>
    [FileType("6", "CIELO06", "ANTECIPAÇÃO DE RECEBÍVEIS COM CV")]
    public class AntecipacaoRecebiveisCv : AbstractTypeFile, ITypeFile
    {
        public void AddLine(List<RecordEdi> lines)
        {
            this.Lines = lines;
        }

        public RecordEdi GetTrailler()
        {
            var header = this.Lines.FirstOrDefault(l => l.TypeRecord == TypeRecordEdi.TreTrailler);

            return header;
        }

        public RecordEdi GetHeader()
        {
            var header = this.Lines.FirstOrDefault(l => l.TypeRecord == TypeRecordEdi.TreHeader);

            return header;
        }

        public void Import()
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import(BatchFiles batchFile)
        {
            throw new NotImplementedException();
        }

        public void Import(BatchFiles batchFile, new_conciliationEntities db)
        {
            throw new NotImplementedException();
        }

        public AntecipacaoRecebiveisCv(List<RecordEdi> lines) : base(lines)
        {
        }
    }
}
