namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MdrOnboarding")]
    public partial class MdrOnboarding
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MdrOnboarding()
        {
            ClientMerchantOnboardingCaptureMethodRates = new HashSet<ClientMerchantOnboardingCaptureMethodRates>();
            MdrNegotiation = new HashSet<MdrNegotiation>();
        }

        public Guid MdrOnboardingId { get; set; }

        public decimal Rate { get; set; }

        public int MccId { get; set; }

        public int ProfileId { get; set; }

        public int BrandId { get; set; }

        public int DaysToPay { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual Brand Brand { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }

        public virtual Mcc Mcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrNegotiation> MdrNegotiation { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
