namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsActiveBlacklist")]
    public partial class ClientMerchantsActiveBlacklist
    {
        [Key]
        public int CMSABId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime Activated { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
