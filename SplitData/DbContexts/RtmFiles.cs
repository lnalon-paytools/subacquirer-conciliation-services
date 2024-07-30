namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmFiles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RtmFiles()
        {
            RtmFilePayments = new HashSet<RtmFilePayments>();
            RtmPaymentErrors = new HashSet<RtmPaymentErrors>();
        }

        [Key]
        public int RtmFileId { get; set; }

        public int RtmFileTypeId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FileUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        [Required]
        [StringLength(12)]
        public string Nsu { get; set; }

        public int QtdPayments { get; set; }

        [Required]
        [StringLength(14)]
        public string TaxId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmFilePayments> RtmFilePayments { get; set; }

        public virtual RtmFileTypes RtmFileTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentErrors> RtmPaymentErrors { get; set; }
    }
}
