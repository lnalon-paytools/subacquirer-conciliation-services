namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackDailyTransactionByCustomer")]
    public partial class CashBackDailyTransactionByCustomer
    {
        [Key]
        [Column(Order = 0)]
        public int CashBackDailyTransactionByCustomerId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string CustomerId { get; set; }

        [Key]
        [Column(Order = 2, TypeName = "datetime2")]
        public DateTime CurrentDay { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int CashBackAccountTransactionDataId { get; set; }

        public virtual CashBackAccountTransactionData CashBackAccountTransactionData { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
