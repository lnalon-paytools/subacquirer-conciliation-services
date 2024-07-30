namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantGroups
    {
        [Key]
        public int ClientMerchantGroupId { get; set; }

        public int MerchantGroupId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime? CreateDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantGroups MerchantGroups { get; set; }
    }
}
