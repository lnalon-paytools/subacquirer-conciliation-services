namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardTransition")]
    public partial class OnBoardTransition
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnBoardTransition()
        {
            OnboardRequestAction = new HashSet<OnboardRequestAction>();
            OnBoardAction = new HashSet<OnBoardAction>();
        }

        public int OnBoardTransitionId { get; set; }

        public int OnboardProcessId { get; set; }

        public int CurrentStateId { get; set; }

        public int NextStateId { get; set; }

        public int OnBoardTransitionActivityId { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestAction> OnboardRequestAction { get; set; }

        public virtual OnBoardState OnBoardState { get; set; }

        public virtual OnBoardState OnBoardState1 { get; set; }

        public virtual OnBoardTransitionActivity OnBoardTransitionActivity { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardAction> OnBoardAction { get; set; }
    }
}
