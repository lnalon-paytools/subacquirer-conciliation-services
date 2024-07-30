namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingPendindSteps
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Step { get; set; }

        public int StepId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }
    }
}
