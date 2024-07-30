namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardTransitionActivity")]
    public partial class OnBoardTransitionActivity
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnBoardTransitionActivity()
        {
            OnBoardTransition = new HashSet<OnBoardTransition>();
        }

        public int OnBoardTransitionActivityId { get; set; }

        public int OnBoardActivityId { get; set; }

        public virtual OnBoardActivity OnBoardActivity { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardTransition> OnBoardTransition { get; set; }
    }
}
