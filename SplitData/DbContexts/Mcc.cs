namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Mcc")]
    public partial class Mcc
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Mcc()
        {
            AcquirerCodeMcc = new HashSet<AcquirerCodeMcc>();
            AdiqFileItems = new HashSet<AdiqFileItems>();
            BoletoMdr = new HashSet<BoletoMdr>();
            ClientMerchantOnboardingCaptureMethods = new HashSet<ClientMerchantOnboardingCaptureMethods>();
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
            ClientMerchants = new HashSet<ClientMerchants>();
            Cnaes = new HashSet<Cnaes>();
            MdrOnboarding = new HashSet<MdrOnboarding>();
            Mdr = new HashSet<Mdr>();
            MerchantCaptureMethod = new HashSet<MerchantCaptureMethod>();
        }

        public int MccId { get; set; }

        [StringLength(512)]
        public string Description { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCodeMcc> AcquirerCodeMcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AdiqFileItems> AdiqFileItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BoletoMdr> BoletoMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingCaptureMethods> ClientMerchantOnboardingCaptureMethods { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchants> ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Cnaes> Cnaes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrOnboarding> MdrOnboarding { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Mdr> Mdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCaptureMethod> MerchantCaptureMethod { get; set; }
    }
}
