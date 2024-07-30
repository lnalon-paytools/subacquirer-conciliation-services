namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantLoginHistories
    {
        [Key]
        public int ClientMerchantLoginHistoryId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime LoginAt { get; set; }

        [Required]
        [StringLength(255)]
        public string IpAddress { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
