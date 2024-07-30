namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackPlan")]
    public partial class CashbackPlan
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackPlan()
        {
            CashbackPlanCustomer = new HashSet<CashbackPlanCustomer>();
            CashbackPlanInvitation = new HashSet<CashbackPlanInvitation>();
        }

        public int CashbackPlanId { get; set; }

        [StringLength(40)]
        public string CashbackPlanName { get; set; }

        public bool? PlanDefault { get; set; }

        public decimal? InviterValue { get; set; }

        public decimal? ReceiverValue { get; set; }

        public DateTime? BeginDate { get; set; }

        public DateTime? EndDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackPlanCustomer> CashbackPlanCustomer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackPlanInvitation> CashbackPlanInvitation { get; set; }
    }
}
