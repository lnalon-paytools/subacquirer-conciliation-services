namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MarketPlaceBulkAnticipationsTransactions
    {
        public int MarketPlaceBulkAnticipationsTransactionsId { get; set; }

        public int MarketPlaceBulkAnticipationsId { get; set; }

        public int SubAcquirersAccountTransactionId { get; set; }

        public decimal? BuckAmount { get; set; }

        public virtual MarketPlaceAccountTransaction MarketPlaceAccountTransaction { get; set; }

        public virtual MarketPlaceBulkAnticipations MarketPlaceBulkAnticipations { get; set; }
    }
}
