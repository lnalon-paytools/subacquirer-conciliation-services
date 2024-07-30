namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantCaptureMethodAntecipation")]
    public partial class MerchantCaptureMethodAntecipation
    {
        [Key]
        public int AntecipationId { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal AutomaticAntecipationRate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public long CaptureMethodId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int DaysForAntecipation { get; set; }

        public decimal? GuaranteeRate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }
    }
}
