namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsHotDeals
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? PercentageBeblue { get; set; }

        public decimal? PercentageEstablishiment { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal? PercentageProvider { get; set; }

        [Key]
        public int ClientMerchantHotDealId { get; set; }

        public int? ClientMerchanstPartnersId { get; set; }

        public bool? Active { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual ClientMerchantsPartners ClientMerchantsPartners { get; set; }
    }
}
