namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CostCenter")]
    public partial class CostCenter
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CostCenter()
        {
            MdrComposition = new HashSet<MdrComposition>();
            RentalMdrComposition = new HashSet<RentalMdrComposition>();
        }

        public int CostCenterId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public decimal? Charging { get; set; }

        public decimal? Fee { get; set; }

        public decimal? Profit { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrComposition> MdrComposition { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalMdrComposition> RentalMdrComposition { get; set; }
    }
}
