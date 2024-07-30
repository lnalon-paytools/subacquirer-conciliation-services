namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SubAcquirersAccount")]
    public partial class SubAcquirersAccount
    {
        public int SubAcquirersAccountId { get; set; }

        public int ClientId { get; set; }

        public decimal? WaitingFunds { get; set; }

        public decimal? Available { get; set; }

        public decimal? Transferred { get; set; }

        public virtual Client Client { get; set; }
    }
}
