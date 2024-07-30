namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CLientMerchantOnboardingKycs
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CLientMerchantOnboardingKycs()
        {
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
        }

        public Guid Id { get; set; }

        [StringLength(255)]
        public string CnpjId { get; set; }

        [StringLength(255)]
        public string CnpjStatus { get; set; }

        [StringLength(255)]
        public string CnpjUrlDashboard { get; set; }

        [StringLength(255)]
        public string CpfId { get; set; }

        [StringLength(255)]
        public string CpfStatus { get; set; }

        [StringLength(255)]
        public string CpfUrlDashboard { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        public DateTime? LastVerificationDate { get; set; }

        public DateTime? NextVerificationDate { get; set; }

        public bool AutomaticVerificationSuccessful { get; set; }

        [StringLength(255)]
        public string AutomaticVerificationId { get; set; }

        public bool? MetamapFailureVerification { get; set; }

        public bool? WentToMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings1 { get; set; }
    }
}
