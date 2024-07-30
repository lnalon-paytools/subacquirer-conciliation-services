namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TransactionProfile")]
    public partial class TransactionProfile
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TransactionProfile()
        {
            AcquirerCodeTaxes = new HashSet<AcquirerCodeTaxes>();
            ClientMerchantOnboardingCaptureMethodRates = new HashSet<ClientMerchantOnboardingCaptureMethodRates>();
            Mdr = new HashSet<Mdr>();
            MdrOnboarding = new HashSet<MdrOnboarding>();
            MdrRepresentative = new HashSet<MdrRepresentative>();
            TradeRepresentativeBrandRates = new HashSet<TradeRepresentativeBrandRates>();
            TradeRepresentativeGroupMdr = new HashSet<TradeRepresentativeGroupMdr>();
            TradeRepresentativePlanBrandRates = new HashSet<TradeRepresentativePlanBrandRates>();
            TransactionProfileBrand = new HashSet<TransactionProfileBrand>();
        }

        [Key]
        public int ProfileId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public int? InstalmentStart { get; set; }

        public int? InstalmentEnd { get; set; }

        public int? SaleTypeId { get; set; }

        public int? RatePlanTypeId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCodeTaxes> AcquirerCodeTaxes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Mdr> Mdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrOnboarding> MdrOnboarding { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrRepresentative> MdrRepresentative { get; set; }

        public virtual RatePlanTypes RatePlanTypes { get; set; }

        public virtual SaleType SaleType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBrandRates> TradeRepresentativeBrandRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupMdr> TradeRepresentativeGroupMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePlanBrandRates> TradeRepresentativePlanBrandRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TransactionProfileBrand> TransactionProfileBrand { get; set; }
    }
}
