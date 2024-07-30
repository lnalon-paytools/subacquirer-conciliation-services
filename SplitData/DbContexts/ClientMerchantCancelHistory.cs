namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantCancelHistory")]
    public partial class ClientMerchantCancelHistory
    {
        public int ClientMerchantCancelHistoryId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal WaitingAmount { get; set; }

        public decimal ProcessingAmount { get; set; }

        public DateTime RunningDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
