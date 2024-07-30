namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmPaymentStatusHistories
    {
        [Key]
        public int RtmPaymentStatusHistoryId { get; set; }

        public int RtmPaymentId { get; set; }

        public int RtmStatusId { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual RtmPayments RtmPayments { get; set; }

        public virtual RtmStatuses RtmStatuses { get; set; }
    }
}
