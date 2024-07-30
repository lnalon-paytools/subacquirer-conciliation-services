namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Brand")]
    public partial class Brand
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Brand()
        {
            AcquirerCodeTaxes = new HashSet<AcquirerCodeTaxes>();
            AdiqFileItems = new HashSet<AdiqFileItems>();
            ClientMerchantOnboardingCaptureMethodRates = new HashSet<ClientMerchantOnboardingCaptureMethodRates>();
            MdrRepresentative = new HashSet<MdrRepresentative>();
            RtmPayments = new HashSet<RtmPayments>();
            TradeRepresentativePlanBrandRates = new HashSet<TradeRepresentativePlanBrandRates>();
            TradeRepresentativeBrandRates = new HashSet<TradeRepresentativeBrandRates>();
            MdrOnboarding = new HashSet<MdrOnboarding>();
            MdrNegotiation = new HashSet<MdrNegotiation>();
            PaymentGatewayTransaction = new HashSet<PaymentGatewayTransaction>();
            Sale = new HashSet<Sale>();
            SaleAcquirer = new HashSet<SaleAcquirer>();
            SaleSplits = new HashSet<SaleSplits>();
            SaleWithoutEC = new HashSet<SaleWithoutEC>();
            TradeRepresentativeGroupMdr = new HashSet<TradeRepresentativeGroupMdr>();
            TransactionProfileBrand = new HashSet<TransactionProfileBrand>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BrandId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool? Active { get; set; }

        [StringLength(8000)]
        public string Icon { get; set; }

        public int? Order { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCodeTaxes> AcquirerCodeTaxes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AdiqFileItems> AdiqFileItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrRepresentative> MdrRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPayments> RtmPayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePlanBrandRates> TradeRepresentativePlanBrandRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBrandRates> TradeRepresentativeBrandRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrOnboarding> MdrOnboarding { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrNegotiation> MdrNegotiation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleAcquirer> SaleAcquirer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleWithoutEC> SaleWithoutEC { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupMdr> TradeRepresentativeGroupMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TransactionProfileBrand> TransactionProfileBrand { get; set; }
    }
}
