namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CLientMerchantKycs
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CLientMerchantKycs()
        {
            ClientMerchants = new HashSet<ClientMerchants>();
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

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime? LastVerificationDate { get; set; }

        public DateTime? NextVerificationDate { get; set; }

        public bool AutomaticVerificationSuccessful { get; set; }

        [StringLength(255)]
        public string AutomaticVerificationId { get; set; }

        public bool? MetamapFailureVerification { get; set; }

        public bool? CameFromOnboarding { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchants> ClientMerchants { get; set; }

        public virtual ClientMerchants ClientMerchants1 { get; set; }
    }
}
