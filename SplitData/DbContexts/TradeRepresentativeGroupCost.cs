namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupCost")]
    public partial class TradeRepresentativeGroupCost
    {
        [Key]
        public int TradeGroupMdrGroupId { get; set; }

        public decimal Cost { get; set; }

        public decimal MinimalEcCost { get; set; }
    }
}
