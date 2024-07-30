namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingAdms
    {
        [Key]
        public int ClientMerchantOnboardingAdmId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(255)]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(255)]
        public string PhoneNumber { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }
    }
}
