using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Detalhes
{
    public class DetalheRo_
    {
        public int TipoRegistroArquivo { get; set; }
        public int EstabelecimentoSubmissor { get; set; }
        public int NumeroRo { get; set; }
        public string Parcela { get; set; }
        public string Filler { get; set; }
        public string Plano { get; set; }
        public int TipoTransação { get; set; } //Código que identifica a transação - vide Tabela II.
        public DateTime DataApresentação { get; set; }
        public DateTime DataPrevistaPagamento { get; set; }
        public DateTime DataEnvioParaBanco { get; set; }
        public int SinalValorBruto { get; set; }
        public decimal ValorBruto { get; set; }
        public string SinalComissão { get; set; }
        public decimal ValorComissão { get; set; }
        public string SinalValorRejeitado { get; set; }
        public decimal ValorRejeitado { get; set; }
        public string SinalValorLiquido { get; set; }
        public decimal ValorLiquido { get; set; }
        public string Banco { get; set; }
        public string Agência { get; set; }
        public string ContaCorrente { get; set; }
        public string StatusPagamento { get; set; }//Identifi ca a situação em que se encontram os créditos enviados ao banco na data da geração do arquivo - vide tabela III. 
        public int QuantidadeCVsAceitos { get; set; }
        public int QuantidadesCVsRejeitados { get; set; }
        public string IdentificadorRevenda { get; set; }
        public DateTime DataCapturaTransação { get; set; }
        public string OrigemAjuste { get; set; }//Identifi ca o tipo de ajuste - Tabela V. Preenchido se o tipo de transação:
        public decimal ValorComplementar { get; set; }
        public string IdentificadorProdutoFinanceiro { get; set; }
        public int NúmeroOperaçãoFinanceira { get; set; }
        public string SinalValorBrutoAntecipado { get; set; }
        public decimal ValorBrutoAntecipado { get; set; }
        public int CódigoBandeira { get; set; }
        public int NumeroUnicoRo { get; set; }
        public int TaxaComissão { get; set; }
        public decimal Tarifa { get; set; }
        public string TaxaGarantia { get; set; }
        public string MeioCaptura { get; set; }//Vide tabela VII. 
        public string NumeroLogicoTerminal { get; set; }
        public string IdentificadorProduto { get; set; }
        public string UsoCielo { get; set; }
    }
}
