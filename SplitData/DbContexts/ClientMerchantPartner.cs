namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantPartner")]
    public partial class ClientMerchantPartner
    {
        public int ClientMerchantPartnerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Phone { get; set; }

        [StringLength(8000)]
        public string CellPhone { get; set; }

        [StringLength(8000)]
        public string Email { get; set; }

        public bool? PEP { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? FinishDate { get; set; }

        public bool? Active { get; set; }

        public decimal? Percentage { get; set; }

        [Required]
        [StringLength(255)]
        public string AddrLine1 { get; set; }

        [StringLength(255)]
        public string AddrLine2 { get; set; }

        [Required]
        [StringLength(120)]
        public string City { get; set; }

        [StringLength(120)]
        public string Country { get; set; }

        [Required]
        [StringLength(120)]
        public string Neighborhood { get; set; }

        [Required]
        [StringLength(5)]
        public string Number { get; set; }

        [Required]
        [StringLength(30)]
        public string State { get; set; }

        [Required]
        [StringLength(8)]
        public string ZipCode { get; set; }

        public DateTime? BirthDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
