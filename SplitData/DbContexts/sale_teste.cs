namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class sale_teste
    {
        [Key]
        [Column(Order = 0)]
        public int SaleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(8000)]
        public string TerminalNsu { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal Amount { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(8000)]
        public string StatusReason { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime StartedAt { get; set; }

        [Key]
        [Column(Order = 6)]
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
        [Column(Order = 7)]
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
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BrandId { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AcquirersId { get; set; }

        [Key]
        [Column(Order = 11)]
        public bool AcquirerConfirmed { get; set; }

        public decimal? AdmAmount { get; set; }

        public int? OldTransactionId { get; set; }

        [Key]
        [Column(Order = 12)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleStatusId { get; set; }

        [Key]
        [Column(Order = 13)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleTypeId { get; set; }

        [Key]
        [Column(Order = 14)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CaptureMethodTerminalsId { get; set; }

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
    }
}
