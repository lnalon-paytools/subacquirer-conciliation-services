using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Models;
using RedeReader.Lines;
using RedeReader.Lines.Credito;
using System;
using System.Collections.Generic;
using System.Text;
using RedeReader.Lines.Financeiro;

namespace RedeReader.Files
{
    [FileType("EEFI", "Extrato de Movimentacao Financeira", 4, "ARQUIVO GERAL DE OPERACOES ACQUIRER")]
    public class FinanceiroFile : AbstractTypeFile, ITypeFile
    {
        //public Header002Credito Header { get; set; }
        //public List<RegistroRequest005> RegistroRequest005 { get; set; }
        //public List<RegistroRvRotativo006> RegistroRvRotativo006 { get; set; }
        //public List<CVNsuRotativo008> CVNsuRotativo008 { get; set; }
        //public List<RegistroRvParceladoSemJuros010> RegistroRvParceladoSemJuros010 { get; set; }
        //public List<ParcelasParceladoSemJuros014> ParcelasParceladoSemJuros014 { get; set; }
        public List<RegistroAnctecipacaoRav> RegistroAnctecipacaoRav { get; set; }
        public List<RegistroAjusteDesagendamento035> RegistroAjusteDesagendamento035 { get; set; }
        //public Trailer028Credito Trailer { get; set; }

        public FinanceiroFile(List<RecordEdi> lines) : base(lines)
        {
            //Header = GetRecord<Header002Credito>();
            //Trailer = GetRecord<Trailer028Credito>();

            //RegistroRequest005 = GetRecords<RegistroRequest005>();
            //RegistroRvRotativo006 = GetRecords<RegistroRvRotativo006>();
            //CVNsuRotativo008 = GetRecords<CVNsuRotativo008>();
            //RegistroRvParceladoSemJuros010 = GetRecords<RegistroRvParceladoSemJuros010>();
            //ParcelasParceladoSemJuros014 = GetRecords<ParcelasParceladoSemJuros014>();
            RegistroAnctecipacaoRav = GetRecords<RegistroAnctecipacaoRav>();
            RegistroAjusteDesagendamento035 = GetRecords<RegistroAjusteDesagendamento035>();
        }

        public void Import()
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db)
        {
           
        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            throw new NotImplementedException();
        }
    }
}
