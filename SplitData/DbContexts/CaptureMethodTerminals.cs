namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CaptureMethodTerminals
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CaptureMethodTerminals()
        {
            Sale = new HashSet<Sale>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        public int CaptureMethodTerminalsId { get; set; }

        public int? MobileSimCardId { get; set; }

        public int TerminalId { get; set; }

        public long CaptureMethodId { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public DateTime? ActivationDate { get; set; }

        public bool? Active { get; set; }

        [Required]
        [StringLength(36)]
        public string Subkey { get; set; }

        [StringLength(8000)]
        public string LogicalNumberId { get; set; }

        public DateTime? DeactivateDate { get; set; }

        [StringLength(255)]
        public string PlataformId { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual MobileSimCard MobileSimCard { get; set; }

        public virtual Terminal Terminal { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
