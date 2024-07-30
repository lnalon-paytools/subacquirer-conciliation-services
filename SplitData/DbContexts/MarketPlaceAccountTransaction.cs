namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MarketPlaceAccountTransaction")]
    public partial class MarketPlaceAccountTransaction
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceAccountTransaction()
        {
            MarketPlaceAccountTransactionPaymentTransactions = new HashSet<MarketPlaceAccountTransactionPaymentTransactions>();
            MarketPlaceBulkAnticipationsTransactions = new HashSet<MarketPlaceBulkAnticipationsTransactions>();
        }

        [Key]
        public int SubAcquirersAccountTransactionId { get; set; }

        [StringLength(36)]
        public string TransactionCode { get; set; }

        public decimal? DebitAmount { get; set; }

        public decimal? CreditAmount { get; set; }

        public decimal? AccountBalance { get; set; }

        public DateTime TransactionDate { get; set; }

        public int SubAcquirersAccountId { get; set; }

        [StringLength(30)]
        public string PaymentReference { get; set; }

        public int SubAcquirersTransactionTypeId { get; set; }

        public decimal? GrossValue { get; set; }

        public decimal? LiquidValue { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string SellerId { get; set; }

        public decimal? AdmAmount { get; set; }

        public decimal? CashbackAmount { get; set; }

        [StringLength(8000)]
        public string CashbackId { get; set; }

        public decimal? Mdr { get; set; }

        public int? Instalments { get; set; }

        public decimal? PayAmount { get; set; }

        public Guid? SalesId { get; set; }

        public bool? IsCashbackTransaction { get; set; }

        public decimal? SellerCommission { get; set; }

        [StringLength(8000)]
        public string PaymentStatus { get; set; }

        public int? ReleasedInstallments { get; set; }

        public decimal? InstalmentsCashback { get; set; }

        public decimal? InstalmentsAmount { get; set; }

        [StringLength(8000)]
        public string TypeSale { get; set; }

        [StringLength(128)]
        public string CustomerId { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        [StringLength(256)]
        public string SerialNumber { get; set; }

        public DateTime? PaymentDate { get; set; }

        public int? ClientMerchantHotDealId { get; set; }

        [StringLength(30)]
        public string PaymentId { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        public int? QtdPos { get; set; }

        public DateTime? PosRentStartDate { get; set; }

        public DateTime? PosRentEndDate { get; set; }

        public int? AcquirerCodeId { get; set; }

        public int? SaleId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Customers Customers { get; set; }

        public virtual MarketPlaceAccount MarketPlaceAccount { get; set; }

        public virtual Sale Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentTransactions> MarketPlaceAccountTransactionPaymentTransactions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceBulkAnticipationsTransactions> MarketPlaceBulkAnticipationsTransactions { get; set; }

        public virtual MarketPlaceTransactionType MarketPlaceTransactionType { get; set; }
    }
}
