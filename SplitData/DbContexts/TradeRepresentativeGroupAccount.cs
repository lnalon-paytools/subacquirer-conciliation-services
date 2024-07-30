namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupAccount")]
    public partial class TradeRepresentativeGroupAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeGroupAccount()
        {
            TradeRepresentativeGroupBalance = new HashSet<TradeRepresentativeGroupBalance>();
        }

        public int TradeRepresentativeGroupAccountId { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public decimal? WaitingFunds { get; set; }

        public decimal? Available { get; set; }

        public decimal blocked { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupBalance> TradeRepresentativeGroupBalance { get; set; }
    }
}
