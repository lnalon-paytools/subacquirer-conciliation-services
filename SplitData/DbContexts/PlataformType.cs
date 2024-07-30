namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PlataformType")]
    public partial class PlataformType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PlataformType()
        {
            ClientMerchantOnboardingCaptureMethods = new HashSet<ClientMerchantOnboardingCaptureMethods>();
            MerchantCaptureMethod = new HashSet<MerchantCaptureMethod>();
        }

        public Guid PlataformTypeId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool? Active { get; set; }

        public bool IsStandard { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethods> ClientMerchantOnboardingCaptureMethods { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCaptureMethod> MerchantCaptureMethod { get; set; }
    }
}
