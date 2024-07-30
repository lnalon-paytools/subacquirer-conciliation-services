namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AntecipationRequestStatus
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AntecipationRequestStatus()
        {
            AntecipationRequest = new HashSet<AntecipationRequest>();
        }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public bool Active { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        public int AntecipationRequestStatusId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AntecipationRequest> AntecipationRequest { get; set; }
    }
}
