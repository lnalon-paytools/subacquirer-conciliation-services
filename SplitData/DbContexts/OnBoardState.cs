namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardState")]
    public partial class OnBoardState
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnBoardState()
        {
            OnboardRequest = new HashSet<OnboardRequest>();
            OnBoardTransition = new HashSet<OnBoardTransition>();
            OnBoardTransition1 = new HashSet<OnBoardTransition>();
            OnBoardActivity = new HashSet<OnBoardActivity>();
        }

        public int OnBoardStateId { get; set; }

        public int OnBoardStateTypesId { get; set; }

        public int OnboardProcessId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string Description { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequest> OnboardRequest { get; set; }

        public virtual OnBoardStateTypes OnBoardStateTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardTransition> OnBoardTransition { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardTransition> OnBoardTransition1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnBoardActivity> OnBoardActivity { get; set; }
    }
}
