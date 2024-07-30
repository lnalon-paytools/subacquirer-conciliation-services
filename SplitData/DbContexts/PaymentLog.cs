namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PaymentLog")]
    public partial class PaymentLog
    {
        public int PaymentLogId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [StringLength(30)]
        public string PaymentId { get; set; }

        public bool? IsOnQueue { get; set; }

        [StringLength(8000)]
        public string Payload { get; set; }

        [StringLength(50)]
        public string PaymentStatus { get; set; }

        [StringLength(8000)]
        public string StackTrace { get; set; }

        public DateTime? DateOnQueue { get; set; }

        [StringLength(30)]
        public string PaymentReference { get; set; }
    }
}
