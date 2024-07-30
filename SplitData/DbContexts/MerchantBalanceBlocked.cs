namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalanceBlocked")]
    public partial class MerchantBalanceBlocked
    {
        [Key]
        public int BalanceBlockedId { get; set; }

        public decimal BlockedAmount { get; set; }

        public int MerchantAccountId { get; set; }

        public int MerchantPaymentId { get; set; }

        public decimal Amount { get; set; }

        public bool Returned { get; set; }

        public bool? Downloaded { get; set; }

        public DateTime? DownloadedDate { get; set; }

        public DateTime? Date { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        public virtual MerchantPayment MerchantPayment { get; set; }
    }
}
