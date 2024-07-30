namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardActivity")]
    public partial class OnBoardActivity
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnBoardActivity()
        {
            OnBoardActivityTarget = new HashSet<OnBoardActivityTarget>();
            OnBoardTransitionActivity = new HashSet<OnBoardTransitionActivity>();
            OnBoardState = new HashSet<OnBoardState>();
        }

        public int OnBoardActivityId { get; set; }

        public int OnBoardActivityTypeId { get; set; }

        public int OnboardProcessId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string Description { get; set; }

        public virtual OnBoardActivityType OnBoardActivityType { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardActivityTarget> OnBoardActivityTarget { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardTransitionActivity> OnBoardTransitionActivity { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardState> OnBoardState { get; set; }
    }
}
