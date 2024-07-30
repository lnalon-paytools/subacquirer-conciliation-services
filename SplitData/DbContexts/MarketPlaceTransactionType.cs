namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MarketPlaceTransactionType")]
    public partial class MarketPlaceTransactionType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MarketPlaceTransactionType()
        {
            MarketPlaceAccountTransaction = new HashSet<MarketPlaceAccountTransaction>();
        }

        [Key]
        public int SubAcquirersTransactionTypeId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }
    }
}
