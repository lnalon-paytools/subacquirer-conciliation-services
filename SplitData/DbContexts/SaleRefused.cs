namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleRefused")]
    public partial class SaleRefused
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SaleRefused()
        {
            SaleRefusedInstallment = new HashSet<SaleRefusedInstallment>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleRefusedId { get; set; }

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

        public int? TradeRepresentativeId { get; set; }

        public Guid? ClientMerchantLinkId { get; set; }

        public decimal TradeRepresentativeGroupAmount { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public decimal TradeGroupAmountComission { get; set; }

        public bool TradeGroupGenerated { get; set; }

        public bool? EnviadoParaUrl { get; set; }

        public decimal TradeGroupAntecipatedComission { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleRefusedInstallment> SaleRefusedInstallment { get; set; }
    }
}
