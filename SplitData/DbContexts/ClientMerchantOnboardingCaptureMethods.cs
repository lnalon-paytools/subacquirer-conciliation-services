namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingCaptureMethods
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantOnboardingCaptureMethods()
        {
            ClientMerchantOnboardingCaptureMethodRates = new HashSet<ClientMerchantOnboardingCaptureMethodRates>();
        }

        [Key]
        public int ClientMerchantOnboardingCaptureMethodId { get; set; }

        public Guid PlataformTypeId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        public int MccId { get; set; }

        public bool IsAutomaticAntecipationActive { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal AutomaticAntecipationRate { get; set; }

        public int MinDaysForAntecipation { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int MachineTotals { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }

        public virtual Mcc Mcc { get; set; }

        public virtual PlataformType PlataformType { get; set; }
    }
}
