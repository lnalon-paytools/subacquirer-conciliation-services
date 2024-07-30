namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ParcelasBackup_20_06_2024
    {
        public decimal? AcquirerAmountSi { get; set; }

        public decimal? AcquirerAntecipatedAmountSi { get; set; }

        public DateTime? AcquirerPaymentDateSi { get; set; }

        public DateTime? AcquirerPrevisionDateSi { get; set; }

        public decimal? AntecipatedAmountSi { get; set; }

        public DateTime? AntecipationDateSi { get; set; }

        public string AuthorizationCodeSi { get; set; }

        public decimal? CashbackAmountSi { get; set; }

        public decimal? GrossAmountSi { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int InstallmentIdSi { get; set; }

        public int? InstalmentNumberSi { get; set; }

        public decimal? NetAmountSi { get; set; }

        public string nsuSi { get; set; }

        public DateTime? PaymentDateSi { get; set; }

        public DateTime? PrevisionPaymentDateSi { get; set; }

        public int? SaleStatusIdSi { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TradeGroupAmountSi { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal TradeGroupAmountComissionSi { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal TradeGroupAntecipatedAmountSi { get; set; }

        public int? TradeGroupStatusIdSi { get; set; }

        public DateTime? TradeGrpoupPaymentDateSi { get; set; }

        public DateTime? TradeGrpoupPrevisionPaymentDateSi { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdParcela { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UrParcelasId { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UrPagamentosId { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(8000)]
        public string StatusUr { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(8000)]
        public string CodUr { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(8000)]
        public string CodUrCrip { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(8000)]
        public string DocEc { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(8000)]
        public string Arranjo { get; set; }

        [Key]
        [Column(Order = 12)]
        public DateTime DtPrevisao { get; set; }

        [Key]
        [Column(Order = 13)]
        [StringLength(8000)]
        public string LayoutArquivo { get; set; }

        [Key]
        [Column(Order = 14)]
        public decimal Valor { get; set; }

        [Key]
        [Column(Order = 15)]
        public bool DisponivelParaBaixa { get; set; }

        [Key]
        [Column(Order = 16)]
        public bool ParaAtualizar { get; set; }

        [Key]
        [Column(Order = 17)]
        public DateTime DtCriacao { get; set; }

        public DateTime? DtEnvio { get; set; }

        public DateTime? DtAtualizacao { get; set; }

        [StringLength(8000)]
        public string docSub { get; set; }

        public decimal? ValorLiquido { get; set; }

        public decimal? ValorAntecipado { get; set; }

        public decimal? ValorAdquirente { get; set; }

        [StringLength(8000)]
        public string TipoContaBancaria { get; set; }

        [StringLength(8000)]
        public string CodBanco { get; set; }

        [StringLength(8000)]
        public string Ispb { get; set; }

        [StringLength(8000)]
        public string Agencia { get; set; }

        [StringLength(8000)]
        public string NumeroConta { get; set; }

        [StringLength(8000)]
        public string DocContaBancaria { get; set; }

        [StringLength(8000)]
        public string MotivoNaoPagamento { get; set; }

        public bool? TemErro { get; set; }

        public int? UrPagamentoStatusId { get; set; }

        [Key]
        [Column(Order = 18)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleId { get; set; }

        [Key]
        [Column(Order = 19)]
        [StringLength(8000)]
        public string TerminalNsu { get; set; }

        public decimal? Amount { get; set; }

        [Key]
        [Column(Order = 20)]
        [StringLength(8000)]
        public string StatusReason { get; set; }

        [Key]
        [Column(Order = 21)]
        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        [Key]
        [Column(Order = 22)]
        public DateTime StartedAt { get; set; }

        [Key]
        [Column(Order = 23)]
        public DateTime FinishedAt { get; set; }

        [StringLength(8000)]
        public string HolderName { get; set; }

        [StringLength(8000)]
        public string LastDigits { get; set; }

        [StringLength(8000)]
        public string FirstDigits { get; set; }

        [StringLength(8000)]
        public string CardExpirationDate { get; set; }

        [Key]
        [Column(Order = 24)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int InstallmentQtd { get; set; }

        [StringLength(8000)]
        public string CardNumber { get; set; }

        [StringLength(8000)]
        public string AcquirerTransactionKey { get; set; }

        public bool? International { get; set; }

        public decimal? AuthorizedAmount { get; set; }

        public decimal? CapturedAmount { get; set; }

        public decimal? CashbackAmount { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public DateTime? AcquirerPayDate { get; set; }

        public DateTime? TransactionDate { get; set; }

        [Key]
        [Column(Order = 25)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BrandId { get; set; }

        [Key]
        [Column(Order = 26)]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Key]
        [Column(Order = 27)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AcquirersId { get; set; }

        [Key]
        [Column(Order = 28)]
        public bool AcquirerConfirmed { get; set; }

        public decimal? AdmAmount { get; set; }

        public int? OldTransactionId { get; set; }

        [Key]
        [Column(Order = 29)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleStatusId { get; set; }

        [Key]
        [Column(Order = 30)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleTypeId { get; set; }

        public int? CaptureMethodTerminalsId { get; set; }

        public long? CaptureMethodId { get; set; }

        public int? MdrNegotiationId { get; set; }

        public decimal? NetAmount { get; set; }

        [StringLength(8000)]
        public string CustomerId { get; set; }

        [StringLength(8000)]
        public string OperationId { get; set; }

        public decimal? Fee { get; set; }

        public decimal? Spread { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public int? AcquirerCodeId { get; set; }

        [StringLength(100)]
        public string ConciliationId { get; set; }

        public int? PaymentGatewayId { get; set; }

        public int? GatewayStatusId { get; set; }

        [StringLength(8000)]
        public string Tid { get; set; }

        [StringLength(48)]
        public string CaptureMode { get; set; }

        public int? BinId { get; set; }

        [StringLength(8000)]
        public string Metadata { get; set; }

        public int? SaleOrigemId { get; set; }

        [Key]
        [Column(Order = 31)]
        public bool IsFraud { get; set; }

        public decimal? AcquirerAntecipatedAmount { get; set; }

        public DateTime? AuthorizedDate { get; set; }

        public DateTime? RefundDate { get; set; }

        public int? SaleAcquirerId { get; set; }

        public int? GatewayTransactionId { get; set; }

        public int? AcquirerMerchantCodeId { get; set; }

        public Guid? ClientMerchantLinkId { get; set; }

        [Key]
        [Column(Order = 32)]
        public decimal TradeRepresentativeGroupAmount { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        [Key]
        [Column(Order = 33)]
        public decimal TradeGroupAmountComission { get; set; }

        [Key]
        [Column(Order = 34)]
        public bool TradeGroupGenerated { get; set; }

        public bool? EnviadoParaUrl { get; set; }

        [Key]
        [Column(Order = 35)]
        public decimal TradeGroupAntecipatedComission { get; set; }

        public int? TradeRepresentativeId { get; set; }

        [Key]
        [Column(Order = 36)]
        public bool Split { get; set; }

        [StringLength(100)]
        public string CodigoDoPedido { get; set; }

        [StringLength(100)]
        public string NsuHostBandeira { get; set; }

        public decimal? CustomerFee { get; set; }

        [StringLength(8000)]
        public string NsuWithoutLeftZeros { get; set; }

        [Key]
        [Column(Order = 37)]
        [StringLength(8000)]
        public string AgenciaUc { get; set; }

        public int? Ap8EfeitosContratoIdUc { get; set; }

        [Key]
        [Column(Order = 38)]
        [StringLength(8000)]
        public string CodBancoUc { get; set; }

        [Key]
        [Column(Order = 39)]
        [StringLength(8000)]
        public string ContaUc { get; set; }

        [Key]
        [Column(Order = 40)]
        [StringLength(8000)]
        public string DigAgenciaUc { get; set; }

        [Key]
        [Column(Order = 41)]
        [StringLength(8000)]
        public string DigContaUc { get; set; }

        [Key]
        [Column(Order = 42)]
        [StringLength(8000)]
        public string DocContaUc { get; set; }

        public bool? IsCercAccountUc { get; set; }

        [Key]
        [Column(Order = 43)]
        [StringLength(8000)]
        public string ISPBUc { get; set; }

        [Key]
        [Column(Order = 44)]
        [StringLength(8000)]
        public string TipoContaUc { get; set; }

        [Key]
        [Column(Order = 45)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UrContasBancariasIdUc { get; set; }

        [Key]
        [Column(Order = 46)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UrPagamentosIdUc { get; set; }

        [Key]
        [Column(Order = 47)]
        public decimal ValorUc { get; set; }
    }
}
