namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardAction")]
    public partial class OnBoardAction
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnBoardAction()
        {
            OnBoardActionTarget = new HashSet<OnBoardActionTarget>();
            OnboardRequestAction = new HashSet<OnboardRequestAction>();
            OnBoardTransition = new HashSet<OnBoardTransition>();
        }

        public int OnBoardActionId { get; set; }

        public int OnBoardActionTypeId { get; set; }

        public int OnboardProcessId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string Description { get; set; }

        public virtual OnBoardActionType OnBoardActionType { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardActionTarget> OnBoardActionTarget { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestAction> OnboardRequestAction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardTransition> OnBoardTransition { get; set; }
    }
}
