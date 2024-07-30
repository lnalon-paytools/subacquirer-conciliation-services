namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantLogs
    {
        [Key]
        public int ClientMerchantLogId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime CreatedAt { get; set; }

        [Required]
        [StringLength(255)]
        public string Message { get; set; }

        [Required]
        [StringLength(255)]
        public string RecordId { get; set; }

        [Required]
        [StringLength(255)]
        public string User { get; set; }

        public int UserId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
