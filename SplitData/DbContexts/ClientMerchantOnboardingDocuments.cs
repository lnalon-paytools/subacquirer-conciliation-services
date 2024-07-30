namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingDocuments
    {
        [Key]
        public int ClientMerchantOnboardingDocumentId { get; set; }

        public int ClientMerchantOnboardingDocumentTypeId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        [Required]
        [StringLength(255)]
        public string DownloadUrl { get; set; }

        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; }

        public int FileSize { get; set; }

        [Required]
        [StringLength(255)]
        public string ContentType { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public int DocumentStatusId { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ClientMerchantOnboardingDocumentTypes ClientMerchantOnboardingDocumentTypes { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }

        public virtual ClientMerchantOnboardingDocumentStatuses ClientMerchantOnboardingDocumentStatuses { get; set; }
    }
}
