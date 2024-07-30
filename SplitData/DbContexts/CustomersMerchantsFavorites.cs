namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CustomersMerchantsFavorites
    {
        [Key]
        public int FavoritesId { get; set; }

        [Required]
        [StringLength(256)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
