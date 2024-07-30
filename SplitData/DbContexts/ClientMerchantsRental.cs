namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsRental")]
    public partial class ClientMerchantsRental
    {
        public int ClientMerchantsRentalId { get; set; }

        public bool isRentalDefault { get; set; }

        public bool isRentalRange { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public bool CustomRanges { get; set; }

        public DateTime? ExemptionDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
