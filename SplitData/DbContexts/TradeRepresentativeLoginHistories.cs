namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeLoginHistories
    {
        [Key]
        public int TradeRepresentativeLoginHistoryId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public DateTime LoginDate { get; set; }

        [Required]
        [StringLength(255)]
        public string RequestIp { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        public bool IsSuccessful { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
