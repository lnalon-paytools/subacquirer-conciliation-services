namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MobileSimCardHistorical")]
    public partial class MobileSimCardHistorical
    {
        public int MobileSimCardHistoricalId { get; set; }

        public DateTime InitialDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int MobileSimCardId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MobileSimCard MobileSimCard { get; set; }
    }
}
