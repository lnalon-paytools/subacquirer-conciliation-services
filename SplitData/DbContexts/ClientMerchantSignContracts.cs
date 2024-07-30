namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantSignContracts
    {
        [Key]
        public int ClientMerchantSignContractId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(14)]
        public string TaxId { get; set; }

        [Required]
        public byte[] SignatureImage { get; set; }

        [Required]
        [StringLength(8000)]
        public string Browser { get; set; }

        [Required]
        [StringLength(255)]
        public string City { get; set; }

        [Required]
        [StringLength(255)]
        public string State { get; set; }

        [Required]
        [StringLength(255)]
        public string Country { get; set; }

        [Required]
        [StringLength(8000)]
        public string Location { get; set; }

        [Required]
        [StringLength(50)]
        public string IpAddress { get; set; }

        public DateTime SignatureDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
