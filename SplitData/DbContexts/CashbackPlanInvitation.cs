namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackPlanInvitation")]
    public partial class CashbackPlanInvitation
    {
        public int CashbackPlanInvitationId { get; set; }

        [StringLength(15)]
        public string TaxInviterId { get; set; }

        [StringLength(15)]
        public string TaxReceiverId { get; set; }

        [StringLength(128)]
        public string InviteFirebase { get; set; }

        public int? CashbackPlanId { get; set; }

        public DateTime? RegisterAppDate { get; set; }

        public DateTime? ReceiveCashbackDate { get; set; }

        public virtual CashbackPlan CashbackPlan { get; set; }
    }
}
