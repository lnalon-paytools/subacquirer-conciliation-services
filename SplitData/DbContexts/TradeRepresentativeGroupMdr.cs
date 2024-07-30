namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupMdr")]
    public partial class TradeRepresentativeGroupMdr
    {
        public int TradeRepresentativeGroupMdrId { get; set; }

        public int BrandId { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public DateTime? StartDate { get; set; }

        public decimal? Rate { get; set; }

        public int ProfileId { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
