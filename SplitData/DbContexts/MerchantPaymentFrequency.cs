namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantPaymentFrequency")]
    public partial class MerchantPaymentFrequency
    {
        [Key]
        public int PaymentFrequencyId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string Type { get; set; }

        [StringLength(8000)]
        public string Cron { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
