namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackPlanCustomer")]
    public partial class CashbackPlanCustomer
    {
        public int CashbackPlanCustomerId { get; set; }

        [StringLength(15)]
        public string TaxInviterId { get; set; }

        public int? CashbackPlanId { get; set; }

        [StringLength(128)]
        public string InviteFirebase { get; set; }

        public decimal? InviterValue { get; set; }

        public decimal? ReceiverValue { get; set; }

        public DateTime? SubscriptionDate { get; set; }

        public DateTime? UnsubscriptionDate { get; set; }

        public virtual CashbackPlan CashbackPlan { get; set; }
    }
}
