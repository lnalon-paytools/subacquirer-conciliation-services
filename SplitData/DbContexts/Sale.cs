namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Sale")]
    public partial class Sale
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Sale()
        {
            CashbackAccountTransactionProducts = new HashSet<CashbackAccountTransactionProducts>();
            MarketPlaceAccountTransaction = new HashSet<MarketPlaceAccountTransaction>();
            MerchantBalanceItem = new HashSet<MerchantBalanceItem>();
            MerchantBalanceOperationSale = new HashSet<MerchantBalanceOperationSale>();
            RtmPaymentInstallments = new HashSet<RtmPaymentInstallments>();
            SaleSplits = new HashSet<SaleSplits>();
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            SaleStatusHistorical = new HashSet<SaleStatusHistorical>();
            SaleInstallment = new HashSet<SaleInstallment>();
            SaleMetadata = new HashSet<SaleMetadata>();
            TransactionsConciliationLog = new HashSet<TransactionsConciliationLog>();
        }

        public int SaleId { get; set; }

        [Required]
        [StringLength(8000)]
        public string TerminalNsu { get; set; }

        public decimal? Amount { get; set; }

        [Required]
        [StringLength(8000)]
        public string StatusReason { get; set; }

        [Required]
        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime FinishedAt { get; set; }

        [StringLength(8000)]
        public string HolderName { get; set; }

        [StringLength(8000)]
        public string LastDigits { get; set; }

        [StringLength(8000)]
        public string FirstDigits { get; set; }

        [StringLength(8000)]
        public string CardExpirationDate { get; set; }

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

        public int BrandId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int AcquirersId { get; set; }

        public bool AcquirerConfirmed { get; set; }

        public decimal? AdmAmount { get; set; }

        public int? OldTransactionId { get; set; }

        public int SaleStatusId { get; set; }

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

        public bool IsFraud { get; set; }

        public decimal? AcquirerAntecipatedAmount { get; set; }

        public DateTime? AuthorizedDate { get; set; }

        public DateTime? RefundDate { get; set; }

        public int? SaleAcquirerId { get; set; }

        public int? GatewayTransactionId { get; set; }

        public int? AcquirerMerchantCodeId { get; set; }

        public Guid? ClientMerchantLinkId { get; set; }

        public decimal TradeRepresentativeGroupAmount { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public decimal TradeGroupAmountComission { get; set; }

        public bool TradeGroupGenerated { get; set; }

        public bool? EnviadoParaUrl { get; set; }

        public decimal TradeGroupAntecipatedComission { get; set; }

        public int? TradeRepresentativeId { get; set; }

        public bool Split { get; set; }

        [StringLength(100)]
        public string CodigoDoPedido { get; set; }

        [StringLength(100)]
        public string NsuHostBandeira { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? CustomerFee { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(8000)]
        public string NsuWithoutLeftZeros { get; set; }

        public virtual Acquirer Acquirer { get; set; }

        public virtual AcquirerCode AcquirerCode { get; set; }

        public virtual AcquirerMerchantCode AcquirerMerchantCode { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual CaptureMethodTerminals CaptureMethodTerminals { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }

        public virtual ClientMerchantLink ClientMerchantLink { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual GatewayStatus GatewayStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }

        public virtual MdrNegotiation MdrNegotiation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceItem> MerchantBalanceItem { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceOperationSale> MerchantBalanceOperationSale { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual PaymentGateway PaymentGateway { get; set; }

        public virtual PaymentGatewayTransaction PaymentGatewayTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentInstallments> RtmPaymentInstallments { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        public virtual SaleAcquirer SaleAcquirer { get; set; }

        public virtual SaleOrigem SaleOrigem { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }

        public virtual SaleType SaleType { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleStatusHistorical> SaleStatusHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleInstallment> SaleInstallment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleMetadata> SaleMetadata { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TransactionsConciliationLog> TransactionsConciliationLog { get; set; }
    }
}
