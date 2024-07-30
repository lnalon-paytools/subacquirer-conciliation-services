namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantCaptureMethod")]
    public partial class MerchantCaptureMethod
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantCaptureMethod()
        {
            AppsCaptureType = new HashSet<AppsCaptureType>();
            BoletoNegotiation = new HashSet<BoletoNegotiation>();
            CaptureMethodTerminals = new HashSet<CaptureMethodTerminals>();
            Installations = new HashSet<Installations>();
            MdrNegotiation = new HashSet<MdrNegotiation>();
            MerchantCaptureMethodAntecipation = new HashSet<MerchantCaptureMethodAntecipation>();
            RentalConfiguration = new HashSet<RentalConfiguration>();
            Sale = new HashSet<Sale>();
            SaleBoleto = new HashSet<SaleBoleto>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        [Key]
        public long CaptureMethodId { get; set; }

        public Guid PlataformTypeId { get; set; }

        public bool? Active { get; set; }

        [Required]
        [StringLength(36)]
        public string AffiliationKey { get; set; }

        [StringLength(8000)]
        public string Url { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? MccId { get; set; }

        [StringLength(8000)]
        public string Mid { get; set; }

        [StringLength(8000)]
        public string Tid { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal AutomaticAntecipationRate { get; set; }

        public bool AutomaticAntecipationActive { get; set; }

        public decimal? GuaranteeRate { get; set; }

        public int DaysForAntecipation { get; set; }

        public int? ShopId { get; set; }

        public decimal? MinimumTariffAmount { get; set; }

        [StringLength(8000)]
        public string ShopIdString { get; set; }

        public int RatePlanTypeId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AppsCaptureType> AppsCaptureType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BoletoNegotiation> BoletoNegotiation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CaptureMethodTerminals> CaptureMethodTerminals { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Installations> Installations { get; set; }

        public virtual Mcc Mcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrNegotiation> MdrNegotiation { get; set; }

        public virtual RatePlanTypes RatePlanTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCaptureMethodAntecipation> MerchantCaptureMethodAntecipation { get; set; }

        public virtual PlataformType PlataformType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalConfiguration> RentalConfiguration { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleBoleto> SaleBoleto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
