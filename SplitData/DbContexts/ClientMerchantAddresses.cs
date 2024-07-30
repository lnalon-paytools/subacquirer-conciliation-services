namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantAddresses
    {
        [Key]
        public int ClientMerchantAddressId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(8)]
        public string PostalCode { get; set; }

        [Required]
        [StringLength(255)]
        public string Street { get; set; }

        [Required]
        [StringLength(2)]
        public string State { get; set; }

        [Required]
        [StringLength(255)]
        public string City { get; set; }

        [Required]
        [StringLength(100)]
        public string AddressNumber { get; set; }

        [Required]
        [StringLength(255)]
        public string Neighborhood { get; set; }

        [Required]
        [StringLength(100)]
        public string Complement { get; set; }

        public bool IsDefault { get; set; }

        public bool IsDeliveryAddress { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
