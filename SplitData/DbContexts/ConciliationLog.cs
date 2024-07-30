namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConciliationLog")]
    public partial class ConciliationLog
    {
        public int ConciliationLogId { get; set; }

        [Required]
        [StringLength(128)]
        public string PaymentId { get; set; }

        [Required]
        [StringLength(5000)]
        public string Payload { get; set; }

        public DateTime? TransactionDate { get; set; }

        public DateTime? ProcessedDate { get; set; }

        public int? LogReason { get; set; }
    }
}
