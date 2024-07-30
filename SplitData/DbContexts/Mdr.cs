namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Mdr")]
    public partial class Mdr
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Mdr()
        {
            ClientMerchantOnboardingCaptureMethodRates = new HashSet<ClientMerchantOnboardingCaptureMethodRates>();
            MdrRepresentative = new HashSet<MdrRepresentative>();
            MdrComposition = new HashSet<MdrComposition>();
            MdrNegotiation = new HashSet<MdrNegotiation>();
        }

        public int MdrId { get; set; }

        public decimal? Charging { get; set; }

        public decimal? Fee { get; set; }

        public decimal? Profit { get; set; }

        public decimal? ProfitPercentage { get; set; }

        public int MccId { get; set; }

        public int ProfileId { get; set; }

        public int? MdrTypeId { get; set; }

        public int? DaysToPay { get; set; }

        public decimal? AntecipationRate { get; set; }

        public decimal? AdmRate { get; set; }

        public bool? AllowAntecipation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }

        public virtual Mcc Mcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrRepresentative> MdrRepresentative { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }

        public virtual MdrType MdrType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrComposition> MdrComposition { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrNegotiation> MdrNegotiation { get; set; }
    }
}
