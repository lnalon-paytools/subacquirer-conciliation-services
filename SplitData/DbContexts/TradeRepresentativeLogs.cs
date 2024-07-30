namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeLogs
    {
        [Key]
        public int TradeRepresentativeLogId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        [StringLength(1000)]
        public string RequestUrl { get; set; }

        [Required]
        [StringLength(8000)]
        public string RequestBody { get; set; }

        [Required]
        [StringLength(10)]
        public string RequestMethod { get; set; }

        [Required]
        [StringLength(8000)]
        public string ResponseBody { get; set; }

        public int ResponseCode { get; set; }

        [Required]
        [StringLength(255)]
        public string RequestIp { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
