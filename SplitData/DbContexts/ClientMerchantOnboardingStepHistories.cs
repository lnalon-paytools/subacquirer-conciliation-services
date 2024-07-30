namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingStepHistories
    {
        [Key]
        public int ClientMerchantOnboardingStepHistoryId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        public int OldClientMerchantOnboardingStepId { get; set; }

        public int NewClientMerchantOnboardingStepId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string UpdatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }

        public virtual ClientMerchantOnboardingSteps ClientMerchantOnboardingSteps { get; set; }

        public virtual ClientMerchantOnboardingSteps ClientMerchantOnboardingSteps1 { get; set; }
    }
}
