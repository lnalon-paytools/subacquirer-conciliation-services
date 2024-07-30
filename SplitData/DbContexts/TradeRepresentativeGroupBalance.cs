namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupBalance")]
    public partial class TradeRepresentativeGroupBalance
    {
        public int TradeRepresentativeGroupBalanceId { get; set; }

        public decimal? BalanceAmount { get; set; }

        public decimal? BalanceOldAmount { get; set; }

        public decimal? Amount { get; set; }

        public decimal? Fee { get; set; }

        public DateTime CreatedDate { get; set; }

        public decimal? NetAmount { get; set; }

        public int QtdAccepted { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int MovementTypeId { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public int? BalanceFutureId { get; set; }

        public int TradeRepresentativeGroupAccountId { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        public virtual TradeRepresentativeGroupAccount TradeRepresentativeGroupAccount { get; set; }
    }
}
