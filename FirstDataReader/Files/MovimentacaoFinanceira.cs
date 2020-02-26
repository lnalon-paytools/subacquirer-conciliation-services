using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirstDataReader.Lines;

namespace FirstDataReader.Files
{
    /// <inheritdoc cref="Import(BaseReader.Context.BatchFiles,BaseReader.Context.new_conciliationEntities)" />
    /// <summary>
    /// O arquivo de Movimentação Financeira demonstra todas as informações dos créditos e débitos realizados no domicílio bancário do estabelecimento. 
    /// Num único arquivo são informados os créditos, as antecipações e os ajustes a crédito ou a débito. 
    /// 000 – Header do Arquivo Identifica o tipo de arquivo e o nome do estabelecimento.
    /// 101 – Header Matriz Identifica a Matriz do estabelecimento.
    /// 102 – Header Regional Identifica a Regional do estabelecimento.
    /// 103 – Header Centralizadora-Subsidiária Identifica a centralizadora do pagamento.
    /// 020 – Resumo de vendas cartão débito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de débito.
    /// 021 – Comprovante de vendas débito Comprovante Cartão de Débito.
    /// 022 – Resumo de vendas crédito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de crédito. 
    /// 023 – Comprovante de vendas - cartão crédito Identifica a transação de crédito.
    /// 024 – Resumo de vendas crédito parcelado Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de parcelado loja (parcelado sem juros).
    /// 026 – Comprovante de vendas parcelado Identifica a transação de parcelado loja.
    /// 027 - Pagamentos e Valores Suspensos Pagamentos e Valores Suspensos que estão suspensos (refere-se às vendas de Débito e Crédito). 
    /// 030 – Ajustes Processados Ajustes negativos/positivos que foram debitados ou creditados. 
    /// 031 - Ajustes Programados Ajustes Programados (Lançamentos Futuros - Débito ou crédito ao cliente).
    /// 032 - Solicitações de Cópia Solicitações de Cópia (Comprovação Vendas - Contestação).
    /// 203 – Trailer Centralizadora-Subsidiaria.
    /// 202 – Trailer Regional.
    /// 201 – Trailer Matriz.
    /// 999 – Trailer do arquivo.
    /// </summary>
    [FileType("Movimentação Financeira", "BIN-FISRTDATA", 6, "O arquivo de Movimentação Financeira demonstra todas as informações dos créditos e débitos realizados no domicílio bancário do estabelecimento.", Order = 2)]
    public class MovimentacaoFinanceira : AbstractTypeFile, ITypeFile
    {
        public Line000 Header { get; set; }
       
        public List<Line020> ResumoVendasDebito { get; set; }
        public List<Line021> ComprovanteVendasDebito { get; set; }
        public List<Line022> ResumoVendasCredito { get; set; }
        public List<Line023> ComprovanteVendasCredito { get; set; }
        public List<Line024> ResumoVendasCreditoParcelado { get; set; }
        public List<Line026> ComprovanteVendasCreditoParcelado { get; set; }
        public List<Line027> PagamentoSuspensos { get; set; }
        public List<Line030> AjustesProcessados { get; set; }
        public List<Line031> AjustesProgramados { get; set; }
        public List<Line032> SolicitacoesCopia { get; set; }


        public Line999 Trailer { get; set; }

        public MovimentacaoFinanceira(List<RecordEdi> lines) : base(lines)
        {
            Header = GetRecord<Line000>();

            ResumoVendasDebito = GetRecords<Line020>();
            ComprovanteVendasDebito = GetRecords<Line021>();
            ResumoVendasCredito = GetRecords<Line022>();
            ComprovanteVendasCredito = GetRecords<Line023>();
            ResumoVendasCreditoParcelado = GetRecords<Line024>();
            ComprovanteVendasCreditoParcelado = GetRecords<Line026>();

            PagamentoSuspensos = GetRecords<Line027>();
            AjustesProcessados = GetRecords<Line030>();
            AjustesProgramados = GetRecords<Line031>();
            SolicitacoesCopia = GetRecords<Line032>();

            Trailer = GetRecord<Line999>();
        }

        public void Import()
        {
            throw new NotImplementedException();
        }


        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import( new_conciliationEntities db)
        {
            //throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            //throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            //throw new NotImplementedException();
        }
    }
}
