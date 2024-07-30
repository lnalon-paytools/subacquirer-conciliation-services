namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalanceFuture")]
    public partial class MerchantBalanceFuture
    {
        [Key]
        public int BalanceFutureId { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ReleaseDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string Description { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public bool Released { get; set; }

        public int MerchantAccountId { get; set; }

        public int? MovementTypeId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        public virtual MovementType MovementType { get; set; }
    }
}
