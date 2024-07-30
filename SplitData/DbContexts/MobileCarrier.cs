namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MobileCarrier")]
    public partial class MobileCarrier
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MobileCarrier()
        {
            CustomerRequests = new HashSet<CustomerRequests>();
            MobileSimCard = new HashSet<MobileSimCard>();
        }

        public int MobileCarrierId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool? Active { get; set; }

        public int? QtdAvaiable { get; set; }

        public int? QtdUsed { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomerRequests> CustomerRequests { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MobileSimCard> MobileSimCard { get; set; }
    }
}
