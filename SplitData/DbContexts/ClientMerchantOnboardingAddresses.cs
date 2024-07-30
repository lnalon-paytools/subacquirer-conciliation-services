namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingAddresses
    {
        [Key]
        public int ClientMerchantOnboardingAddressId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        [Required]
        [StringLength(255)]
        public string Street { get; set; }

        [Required]
        [StringLength(255)]
        public string Complement { get; set; }

        [Required]
        [StringLength(10)]
        public string StreetNumber { get; set; }

        [Required]
        [StringLength(255)]
        public string Neighborhood { get; set; }

        [Required]
        [StringLength(255)]
        public string City { get; set; }

        [Required]
        [StringLength(2)]
        public string State { get; set; }

        [Required]
        [StringLength(8)]
        public string Postalcode { get; set; }

        public bool IsDefault { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }
    }
}
