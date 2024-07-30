namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MarketPlaceBulkAnticipations
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceBulkAnticipations()
        {
            MarketPlaceBulkAnticipationsTransactions = new HashSet<MarketPlaceBulkAnticipationsTransactions>();
        }

        public int MarketPlaceBulkAnticipationsId { get; set; }

        public DateTime? PaymentDate { get; set; }

        public decimal? RequestedAmount { get; set; }

        [StringLength(8000)]
        public string Timeframe { get; set; }

        public decimal? Fee { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        public DateTime? DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }

        public int SubAcquirersAccountId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MarketPlaceAccount MarketPlaceAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceBulkAnticipationsTransactions> MarketPlaceBulkAnticipationsTransactions { get; set; }
    }
}
