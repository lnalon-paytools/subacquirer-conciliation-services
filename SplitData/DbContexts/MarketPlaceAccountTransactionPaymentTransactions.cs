namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MarketPlaceAccountTransactionPaymentTransactions
    {
        public int MarketPlaceAccountTransactionPaymentId { get; set; }

        public int SubAcquirersAccountTransactionId { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int MarketPlaceAccountTransactionPaymentTransactionsId { get; set; }

        public int MarketPlaceAccountTransactionPaymentMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MarketPlaceAccountTransaction MarketPlaceAccountTransaction { get; set; }

        public virtual MarketPlaceAccountTransactionPayment MarketPlaceAccountTransactionPayment { get; set; }

        public virtual MarketPlaceAccountTransactionPaymentMerchant MarketPlaceAccountTransactionPaymentMerchant { get; set; }
    }
}
