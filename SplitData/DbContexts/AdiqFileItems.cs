namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AdiqFileItems
    {
        [Key]
        public int AdiqFileItemId { get; set; }

        public int? AdiqFileId { get; set; }

        public DateTime CreatedDate { get; set; }

        [StringLength(1000)]
        public string Line { get; set; }

        [StringLength(100)]
        public string CodigoDoRegistro { get; set; }

        [StringLength(100)]
        public string CodigoDoEstabelecimento { get; set; }

        [StringLength(100)]
        public string NsuHostDaTransacao { get; set; }

        public DateTime? DataDaTransacao { get; set; }

        [StringLength(100)]
        public string TipoDeLancamento { get; set; }

        [StringLength(100)]
        public string DataDeLancamento { get; set; }

        [StringLength(100)]
        public string TipoDoProduto { get; set; }

        public int? SaleTypeId { get; set; }

        [StringLength(100)]
        public string MeioDeCaptura { get; set; }

        public decimal? ValorBrutoDaVenda { get; set; }

        [StringLength(100)]
        public string ValorDoDesconto { get; set; }

        public decimal? ValorLiquidoDaVenda { get; set; }

        [StringLength(100)]
        public string NumeroDoCartao { get; set; }

        [StringLength(100)]
        public string NumeroDaParcela { get; set; }

        [StringLength(100)]
        public string NumeroTotalDeParcelas { get; set; }

        [StringLength(100)]
        public string NSUHostDaParcela { get; set; }

        public decimal? ValorBrutoDaParcela { get; set; }

        public decimal? ValordoDescontoDaParcela { get; set; }

        public decimal? ValorLiquidoDaParcela { get; set; }

        [StringLength(10)]
        public string Banco { get; set; }

        [StringLength(100)]
        public string Agencia { get; set; }

        [StringLength(100)]
        public string Conta { get; set; }

        [StringLength(100)]
        public string CodigoDeAutorizacao { get; set; }

        [StringLength(100)]
        public string CodigoDaBandeira { get; set; }

        public int? BrandId { get; set; }

        [StringLength(100)]
        public string CodigoDoProduto { get; set; }

        [StringLength(100)]
        public string ValorTxInterchange { get; set; }

        public decimal? ValorTxAdministracao { get; set; }

        [StringLength(100)]
        public string ValorTxInterchangeParcela { get; set; }

        public decimal? ValorTxAdministracaoParcela { get; set; }

        public decimal? ValorRedutorMultiFronteira { get; set; }

        public decimal? ValorTxdeAntecipacao { get; set; }

        public decimal? ValorLiquidoAntecipado { get; set; }

        [StringLength(100)]
        public string TipoDeTransacao { get; set; }

        [StringLength(100)]
        public string CodigoDoPedido { get; set; }

        [StringLength(100)]
        public string SiglaPais { get; set; }

        [StringLength(100)]
        public string NumerodeTerminal { get; set; }

        [StringLength(100)]
        public string IdEnvelope { get; set; }

        [StringLength(100)]
        public string Trace { get; set; }

        [StringLength(100)]
        public string ContaDePagamento { get; set; }

        [StringLength(100)]
        public string IdentificacaoFinanceiraDoPayware { get; set; }

        [StringLength(100)]
        public string IdentificacaoAntecipacaoDoPayware { get; set; }

        [StringLength(100)]
        public string IdentificacaoPagamentoDoPayware { get; set; }

        [StringLength(100)]
        public string CodigoDoComercioPayware { get; set; }

        [StringLength(100)]
        public string CodigoDoFilialPayware { get; set; }

        [StringLength(100)]
        public string MccCode { get; set; }

        public int? MccId { get; set; }

        [StringLength(100)]
        public string SegregacaoAdquirentePayware { get; set; }

        [StringLength(100)]
        public string NsuHostTerminal { get; set; }

        [StringLength(100)]
        public string Reservado { get; set; }

        [StringLength(100)]
        public string Nseq { get; set; }

        public DateTime? DataDaTransacaoAj { get; set; }

        [StringLength(100)]
        public string HorarioDaTransacao { get; set; }

        [StringLength(100)]
        public string TipoDeAjuste { get; set; }

        [StringLength(100)]
        public string CodigoDoAjuste { get; set; }

        [StringLength(100)]
        public string DescricaoDoMotivoDoAjuste { get; set; }

        public decimal? ValorBruto { get; set; }

        public decimal? ValorLiq { get; set; }

        [StringLength(100)]
        public string Filler { get; set; }

        [StringLength(100)]
        public string NSUHostOriginal { get; set; }

        public DateTime? DataTransacaoOriginal { get; set; }

        [StringLength(100)]
        public string NSUHost { get; set; }

        [StringLength(100)]
        public string ValorBrutoCancelamento { get; set; }

        [StringLength(100)]
        public string ValorBrutoParcelaCancelamento { get; set; }

        [StringLength(100)]
        public string ValorDescontoComissao { get; set; }

        public decimal? ValorLiquidoCancelamento { get; set; }

        [StringLength(100)]
        public string ValorBrutoTransacaoOriginal { get; set; }

        [StringLength(100)]
        public string ValorLiquidoTransacaoOriginal { get; set; }

        [StringLength(100)]
        public string ValorComissaoOriginal { get; set; }

        [StringLength(100)]
        public string NumeroDaParcelasTransacaoOriginal { get; set; }

        [StringLength(100)]
        public string CodAutorizacaoTrasacaoOriginal { get; set; }

        public virtual AdiqFiles AdiqFiles { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual Mcc Mcc { get; set; }

        public virtual SaleType SaleType { get; set; }
    }
}
