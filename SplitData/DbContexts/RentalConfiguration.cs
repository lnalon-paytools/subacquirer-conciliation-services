namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentalConfiguration")]
    public partial class RentalConfiguration
    {
        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        public int? InitialExemptionDays { get; set; }

        public DateTime ExemptionPeriodStartDate { get; set; }

        public DateTime ExemptionPeriodEndDate { get; set; }

        public decimal? Discount { get; set; }

        public decimal? ChargeAmount { get; set; }

        public long CaptureMethodId { get; set; }

        public int RentalMdrId { get; set; }

        public DateTime? CreateDate { get; set; }

        public bool? Active { get; set; }

        [Key]
        public int ConfigurationId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime? DeactiveDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual RentalMdr RentalMdr { get; set; }
    }
}
