namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeApiKey")]
    public partial class TradeRepresentativeApiKey
    {
        public int TradeRepresentativeApiKeyId { get; set; }

        public int? TradeRepresentativeId { get; set; }

        [StringLength(8000)]
        public string Api_key { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool? Active { get; set; }

        [StringLength(8000)]
        public string CreatedBy { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }
    }
}
