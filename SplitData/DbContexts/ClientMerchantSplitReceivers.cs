namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantSplitReceivers
    {
        [Key]
        public int ClientMerchantSplitReceiverId { get; set; }

        public int? ClientMerchantSplitRuleId { get; set; }

        public int? ClientMerchantReceiverId { get; set; }

        public int PercentageAttributed { get; set; }

        public decimal Amount { get; set; }

        public bool IsPercentage { get; set; }

        public virtual ClientMerchantReceivers ClientMerchantReceivers { get; set; }

        public virtual ClientMerchantSplitRules ClientMerchantSplitRules { get; set; }
    }
}
