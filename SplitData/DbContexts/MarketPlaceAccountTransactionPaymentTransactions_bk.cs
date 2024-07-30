namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MarketPlaceAccountTransactionPaymentTransactions_bk
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MarketPlaceAccountTransactionPaymentId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SubAcquirersAccountTransactionId { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Key]
        [Column(Order = 3)]
        public int MarketPlaceAccountTransactionPaymentTransactionsId { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MarketPlaceAccountTransactionPaymentMerchantId { get; set; }
    }
}
