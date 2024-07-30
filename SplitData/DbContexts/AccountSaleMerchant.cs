namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AccountSaleMerchant")]
    public partial class AccountSaleMerchant
    {
        public long AccountSaleMerchantId { get; set; }

        public int Day { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public decimal Sum { get; set; }

        public int Total { get; set; }

        public decimal Avg { get; set; }

        public int TotalDenied { get; set; }

        public int TotalApproved { get; set; }

        public int TotalCard { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
