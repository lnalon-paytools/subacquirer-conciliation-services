namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsRatingValues
    {
        [Key]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal? RatingAverage { get; set; }

        public int? RatingCount { get; set; }

        public int? RatingTotal { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
