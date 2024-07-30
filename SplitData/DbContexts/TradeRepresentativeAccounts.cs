namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeAccounts
    {
        [Key]
        public int TradeRepresentativeAccountId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public decimal Available { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }
    }
}
