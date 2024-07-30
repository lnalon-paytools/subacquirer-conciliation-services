namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleClosing")]
    public partial class SaleClosing
    {
        public int SaleClosingId { get; set; }

        [StringLength(8000)]
        public string MerchantId { get; set; }

        public DateTime? MovementDate { get; set; }

        public int? MovementCount { get; set; }

        public decimal? MovementAmount { get; set; }

        public bool? Processed { get; set; }
    }
}
