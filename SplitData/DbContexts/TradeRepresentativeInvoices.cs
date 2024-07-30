namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeInvoices
    {
        [Key]
        public Guid TradeRepresentativeInvoiceId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Url { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(8000)]
        public string Observation { get; set; }

        public int? TradeRepresentativeInvoiceStatusId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        public virtual TradeRepresentativeInvoiceStatuses TradeRepresentativeInvoiceStatuses { get; set; }
    }
}
