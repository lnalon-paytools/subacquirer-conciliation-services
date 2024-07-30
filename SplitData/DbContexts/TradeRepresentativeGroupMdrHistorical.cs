namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupMdrHistorical")]
    public partial class TradeRepresentativeGroupMdrHistorical
    {
        [Key]
        public int TradeRepresentativeGroupMdrId { get; set; }

        public int BrandId { get; set; }

        public DateTime? StartDate { get; set; }

        public decimal? Rate { get; set; }

        public int ProfileId { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public DateTime EndDate { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
