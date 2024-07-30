namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RentEstablishments
    {
        [Key]
        public int RentEstablishmentId { get; set; }

        public decimal MaxVolume { get; set; }

        public decimal MinVolume { get; set; }

        public decimal Discount { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public bool Active { get; set; }

        public int? RentalRangeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public DateTime? DeactiveDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual RentalRange RentalRange { get; set; }
    }
}
