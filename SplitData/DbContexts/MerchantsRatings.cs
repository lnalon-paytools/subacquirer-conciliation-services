namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MerchantsRatings
    {
        [Key]
        public int MerchantsRatingId { get; set; }

        public int Rating { get; set; }

        public DateTime Date { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public virtual Customers Customers { get; set; }

        public virtual Merchants Merchants { get; set; }
    }
}
