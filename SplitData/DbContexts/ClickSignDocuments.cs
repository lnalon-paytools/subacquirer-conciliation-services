namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClickSignDocuments
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClickSignDocuments()
        {
            ClickSignDocumentStatusHistories = new HashSet<ClickSignDocumentStatusHistories>();
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
        }

        [Key]
        public int ClickSignDocumentId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        public int ClickSignDocumentStatusId { get; set; }

        [Required]
        [StringLength(255)]
        public string SignerName { get; set; }

        [Required]
        [StringLength(14)]
        public string SignerTaxId { get; set; }

        [Required]
        [StringLength(255)]
        public string SignerEmail { get; set; }

        [Required]
        [StringLength(36)]
        public string SignerKey { get; set; }

        [Required]
        [StringLength(36)]
        public string DocumentKey { get; set; }

        [Required]
        [StringLength(36)]
        public string RequestSignatureKey { get; set; }

        [Required]
        [StringLength(255)]
        public string DocumentPath { get; set; }

        [Required]
        [StringLength(5000)]
        public string RawDocumentUrl { get; set; }

        [Required]
        [StringLength(5000)]
        public string SignedDocumentUrl { get; set; }

        [Required]
        [StringLength(255)]
        public string RequestName { get; set; }

        [Required]
        [StringLength(500)]
        public string ErrorMessages { get; set; }

        public DateTime? SignedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime DeadlineAt { get; set; }

        public virtual ClickSignDocumentStatuses ClickSignDocumentStatuses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClickSignDocumentStatusHistories> ClickSignDocumentStatusHistories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings1 { get; set; }
    }
}
