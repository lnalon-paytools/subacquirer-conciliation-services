namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MarketPlaceAccountTransactionPayment")]
    public partial class MarketPlaceAccountTransactionPayment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceAccountTransactionPayment()
        {
            MarketPlaceAccountTransactionPaymentMerchant = new HashSet<MarketPlaceAccountTransactionPaymentMerchant>();
            MarketPlaceAccountTransactionPaymentTransactions = new HashSet<MarketPlaceAccountTransactionPaymentTransactions>();
        }

        public int MarketPlaceAccountTransactionPaymentId { get; set; }

        public int? Lot { get; set; }

        [StringLength(8000)]
        public string NameFile { get; set; }

        public DateTime? CreateDate { get; set; }

        public int? QtdTransactions { get; set; }

        public decimal? Amount { get; set; }

        public DateTime? SendDate { get; set; }

        public DateTime? ReceiveDate { get; set; }

        public bool? Pay { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentMerchant> MarketPlaceAccountTransactionPaymentMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentTransactions> MarketPlaceAccountTransactionPaymentTransactions { get; set; }
    }
}
