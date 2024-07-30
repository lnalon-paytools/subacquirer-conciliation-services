namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercContractEffects
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CercContractEffects()
        {
            CercAppliedEffects = new HashSet<CercAppliedEffects>();
        }

        [Key]
        public int CercContractEffectId { get; set; }

        [StringLength(8000)]
        public string AcquirerTaxId { get; set; }

        public short? URConstitutionStatus { get; set; }

        [StringLength(8000)]
        public string FinalReceiverUser { get; set; }

        [StringLength(8000)]
        public string BrandArrangement { get; set; }

        public DateTime? SettledAt { get; set; }

        [StringLength(8000)]
        public string URHolderTaxId { get; set; }

        public int CercUrId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercAppliedEffects> CercAppliedEffects { get; set; }

        public virtual CercUrs CercUrs { get; set; }
    }
}
