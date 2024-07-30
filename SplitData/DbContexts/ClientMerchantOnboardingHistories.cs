namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingHistories
    {
        [Key]
        public int ClientMerchantOnboardingHistoryId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }
    }
}
