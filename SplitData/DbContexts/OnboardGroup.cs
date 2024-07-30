namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardGroup")]
    public partial class OnboardGroup
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnboardGroup()
        {
            OnBoardActionTarget = new HashSet<OnBoardActionTarget>();
            OnBoardActivityTarget = new HashSet<OnBoardActivityTarget>();
            OnboardUser = new HashSet<OnboardUser>();
        }

        public int OnboardGroupId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public int OnboardProcessId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardActionTarget> OnBoardActionTarget { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardActivityTarget> OnBoardActivityTarget { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardUser> OnboardUser { get; set; }
    }
}
