namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CloudWalkCalback")]
    public partial class CloudWalkCalback
    {
        public int Id { get; set; }

        [StringLength(8000)]
        public string Nsu { get; set; }

        [StringLength(8000)]
        public string Brand { get; set; }

        [StringLength(8000)]
        public string HolderName { get; set; }

        [StringLength(8000)]
        public string CardNumber { get; set; }

        public decimal? Amount { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        [StringLength(8000)]
        public string Acquirer { get; set; }

        [StringLength(8000)]
        public string StatusReason { get; set; }

        [StringLength(8000)]
        public string CaptureMethod { get; set; }

        [StringLength(8000)]
        public string PaymentMethod { get; set; }

        [StringLength(8000)]
        public string TransactionId { get; set; }

        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        [StringLength(8000)]
        public string SerialNumber { get; set; }

        [StringLength(8000)]
        public string LogicalNumber { get; set; }
    }
}
