namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeGroupCallUrls
    {
        [StringLength(8000)]
        public string Id { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public Guid WebApiId { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
