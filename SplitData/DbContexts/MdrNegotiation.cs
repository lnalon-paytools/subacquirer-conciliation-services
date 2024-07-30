namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MdrNegotiation")]
    public partial class MdrNegotiation
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MdrNegotiation()
        {
            Sale = new HashSet<Sale>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        public int MdrNegotiationId { get; set; }

        public decimal? Rate { get; set; }

        public decimal? Discount { get; set; }

        public int BrandId { get; set; }

        public long CaptureMethodId { get; set; }

        public int MdrId { get; set; }

        public decimal? FlatRate { get; set; }

        public decimal? MinimumDiscountAmount { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? AntecipationDiscount { get; set; }

        public decimal? AdmDiscount { get; set; }

        public decimal? AdmFlatRate { get; set; }

        public decimal? AntecipationFlatRate { get; set; }

        public int? MdrRepresentativeId { get; set; }

        public Guid? MdrOnboardingId { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual Mdr Mdr { get; set; }

        public virtual MdrRepresentative MdrRepresentative { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual MdrOnboarding MdrOnboarding { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
