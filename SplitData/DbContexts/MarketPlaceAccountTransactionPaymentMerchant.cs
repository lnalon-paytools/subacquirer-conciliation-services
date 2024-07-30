namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MarketPlaceAccountTransactionPaymentMerchant")]
    public partial class MarketPlaceAccountTransactionPaymentMerchant
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceAccountTransactionPaymentMerchant()
        {
            MarketPlaceAccountTransactionPaymentTransactions = new HashSet<MarketPlaceAccountTransactionPaymentTransactions>();
        }

        public int MarketPlaceAccountTransactionPaymentMerchantId { get; set; }

        public int? Count { get; set; }

        public decimal? LiquidValue { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        public int MarketPlaceAccountTransactionPaymentId { get; set; }

        public string LoteNumber { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MarketPlaceAccountTransactionPayment MarketPlaceAccountTransactionPayment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentTransactions> MarketPlaceAccountTransactionPaymentTransactions { get; set; }
    }
}
