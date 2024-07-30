namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MobileSimCard")]
    public partial class MobileSimCard
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MobileSimCard()
        {
            CaptureMethodTerminals = new HashSet<CaptureMethodTerminals>();
            Installations = new HashSet<Installations>();
            MobileSimCardHistorical = new HashSet<MobileSimCardHistorical>();
        }

        public int MobileSimCardId { get; set; }

        public int MobileCarrierId { get; set; }

        public int ApnId { get; set; }

        [StringLength(8000)]
        public string SerialNumber { get; set; }

        public bool? Active { get; set; }

        [StringLength(8000)]
        public string Owner { get; set; }

        public int? MobileStatusId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CaptureMethodTerminals> CaptureMethodTerminals { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Installations> Installations { get; set; }

        public virtual MobileCarrier MobileCarrier { get; set; }

        public virtual MobileCarrierApn MobileCarrierApn { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MobileSimCardHistorical> MobileSimCardHistorical { get; set; }
    }
}
