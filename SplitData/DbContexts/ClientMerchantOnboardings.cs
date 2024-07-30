namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardings
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantOnboardings()
        {
            ClickSignDocuments1 = new HashSet<ClickSignDocuments>();
            ClientMerchantOnboardingAddresses = new HashSet<ClientMerchantOnboardingAddresses>();
            ClientMerchantOnboardingAdms = new HashSet<ClientMerchantOnboardingAdms>();
            ClientMerchantOnboardingBankAccounts = new HashSet<ClientMerchantOnboardingBankAccounts>();
            ClientMerchantOnboardingCaptureMethods = new HashSet<ClientMerchantOnboardingCaptureMethods>();
            ClientMerchantOnboardingDocuments = new HashSet<ClientMerchantOnboardingDocuments>();
            ClientMerchantOnboardingHistories = new HashSet<ClientMerchantOnboardingHistories>();
            CLientMerchantOnboardingKycs1 = new HashSet<CLientMerchantOnboardingKycs>();
            ClientMerchantOnboardingPendindSteps = new HashSet<ClientMerchantOnboardingPendindSteps>();
            ClientMerchantOnboardingPhones = new HashSet<ClientMerchantOnboardingPhones>();
            ClientMerchantOnboardingStepHistories = new HashSet<ClientMerchantOnboardingStepHistories>();
        }

        [Key]
        public int ClientMerchantOnboardingId { get; set; }

        public int MccId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public int? EstablishmenTypeId { get; set; }

        public int LastOnboardingStepId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string LegalName { get; set; }

        [Required]
        [StringLength(14)]
        public string TaxId { get; set; }

        [StringLength(255)]
        public string SoftDescription { get; set; }

        public DateTime RegisterDate { get; set; }

        [Required]
        [StringLength(255)]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(255)]
        public string ContractNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string Obs { get; set; }

        public decimal RentValue { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DocumentStatusId { get; set; }

        [StringLength(1000)]
        public string DescriptionRejectedDocumentsType { get; set; }

        public int? LastClickSignDocumentId { get; set; }

        [StringLength(100)]
        public string Cnae { get; set; }

        [Required]
        [StringLength(8000)]
        public string LineOfBusiness { get; set; }

        public decimal TotalRevenueYear { get; set; }

        public decimal MonthlyRevenue { get; set; }

        public decimal AvarageRevenue { get; set; }

        [StringLength(255)]
        public string SocialProfile { get; set; }

        public int TerminalQtd { get; set; }

        public Guid? CLientMerchantOnboardingKycId { get; set; }

        [StringLength(255)]
        public string CreatedBy { get; set; }

        [Required]
        [StringLength(255)]
        public string TrackingCode { get; set; }

        public virtual ClickSignDocuments ClickSignDocuments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClickSignDocuments> ClickSignDocuments1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingAddresses> ClientMerchantOnboardingAddresses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingAdms> ClientMerchantOnboardingAdms { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingBankAccounts> ClientMerchantOnboardingBankAccounts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethods> ClientMerchantOnboardingCaptureMethods { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingDocuments> ClientMerchantOnboardingDocuments { get; set; }

        public virtual ClientMerchantOnboardingDocumentStatuses ClientMerchantOnboardingDocumentStatuses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingHistories> ClientMerchantOnboardingHistories { get; set; }

        public virtual CLientMerchantOnboardingKycs CLientMerchantOnboardingKycs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CLientMerchantOnboardingKycs> CLientMerchantOnboardingKycs1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingPendindSteps> ClientMerchantOnboardingPendindSteps { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingPhones> ClientMerchantOnboardingPhones { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingStepHistories> ClientMerchantOnboardingStepHistories { get; set; }

        public virtual EstablishmenTypes EstablishmenTypes { get; set; }

        public virtual ClientMerchantOnboardingSteps ClientMerchantOnboardingSteps { get; set; }

        public virtual Mcc Mcc { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
