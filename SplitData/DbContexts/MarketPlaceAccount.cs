namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MarketPlaceAccount")]
    public partial class MarketPlaceAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceAccount()
        {
            MarketPlaceBulkAnticipations = new HashSet<MarketPlaceBulkAnticipations>();
            MarketPlaceAccountTransaction = new HashSet<MarketPlaceAccountTransaction>();
        }

        [Key]
        public int SubAcquirersAccountId { get; set; }

        public int ClientId { get; set; }

        public decimal? WaitingFunds { get; set; }

        public decimal? Available { get; set; }

        public decimal? Transferred { get; set; }

        public virtual Client Client { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceBulkAnticipations> MarketPlaceBulkAnticipations { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }
    }
}
