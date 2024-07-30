namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardRequest")]
    public partial class OnboardRequest
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OnboardRequest()
        {
            OnboardRequestAction = new HashSet<OnboardRequestAction>();
            OnboardRequestData = new HashSet<OnboardRequestData>();
            OnboardRequestFile = new HashSet<OnboardRequestFile>();
            OnboardRequestNote = new HashSet<OnboardRequestNote>();
            OnboardUser1 = new HashSet<OnboardUser>();
        }

        public int OnboardRequestId { get; set; }

        public int OnboardProcessId { get; set; }

        [StringLength(8000)]
        public string Title { get; set; }

        public DateTime DateRequest { get; set; }

        public int OnboardProcessUserId { get; set; }

        [StringLength(8000)]
        public string UserName { get; set; }

        public int CurrentStateId { get; set; }

        public virtual OnboardProcess OnboardProcess { get; set; }

        public virtual OnBoardState OnBoardState { get; set; }

        public virtual OnboardUser OnboardUser { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestAction> OnboardRequestAction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestData> OnboardRequestData { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestFile> OnboardRequestFile { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardRequestNote> OnboardRequestNote { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OnboardUser> OnboardUser1 { get; set; }
    }
}
