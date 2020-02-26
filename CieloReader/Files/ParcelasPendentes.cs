using System;
using System.Collections.Generic;
using System.Linq;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.Models;

namespace CieloReader.Files
{
    [FileType("8", "CIELO03", "PARCELAS PENDENTES")]
    public class ParcelasPendentes : AbstractTypeFile, ITypeFile
    {
        public ParcelasPendentes()
        {

        }

        public void AddLine(List<RecordEdi> Lines)
        {
            this.Lines = Lines;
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
            
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new System.NotImplementedException();
        }

        public void Import(BatchFiles batchFile)
        {
            throw new System.NotImplementedException();
        }

        public void Import(BatchFiles batchFile, new_conciliationEntities db)
        {
            throw new NotImplementedException();
        }
    }
}
