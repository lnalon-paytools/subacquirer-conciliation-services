namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercUrs
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CercUrs()
        {
            CercContractEffects = new HashSet<CercContractEffects>();
            CercUrAccounts = new HashSet<CercUrAccounts>();
            CercUrInstallments = new HashSet<CercUrInstallments>();
        }

        [Key]
        public int CercUrId { get; set; }

        [Required]
        [StringLength(8000)]
        public string UrStatus { get; set; }

        [Required]
        [StringLength(8000)]
        public string UrCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string UrCodeHash { get; set; }

        [Required]
        [StringLength(8000)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(8000)]
        public string BrandArrangement { get; set; }

        public DateTime PrevisionDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string FileType { get; set; }

        public decimal GrossAmount { get; set; }

        public bool AvailableToSettle { get; set; }

        public bool ToUpdate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? SendedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(8000)]
        public string RefuseReason { get; set; }

        public decimal? NetAmount { get; set; }

        public decimal? AntecipationAmount { get; set; }

        public decimal? AcquirerAmount { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string AzureStorageFilePath { get; set; }

        public int? ResultStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercContractEffects> CercContractEffects { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercUrAccounts> CercUrAccounts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercUrInstallments> CercUrInstallments { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
