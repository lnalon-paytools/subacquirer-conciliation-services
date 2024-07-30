namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativePaymentStatusHistories
    {
        [Key]
        public int TradeRepresentativePaymentStatusHistoryId { get; set; }

        public int TradeRepresentativePaymentId { get; set; }

        public int TradeRepresentativePaymentStatusId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual TradeRepresentativePayments TradeRepresentativePayments { get; set; }

        public virtual TradeRepresentativePaymentStatuses TradeRepresentativePaymentStatuses { get; set; }
    }
}
