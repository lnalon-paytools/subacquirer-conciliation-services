namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MobileCarrierApn")]
    public partial class MobileCarrierApn
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MobileCarrierApn()
        {
            MobileSimCard = new HashSet<MobileSimCard>();
        }

        [Key]
        public int ApnId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Uri { get; set; }

        [Required]
        [StringLength(8000)]
        public string User { get; set; }

        [Required]
        [StringLength(8000)]
        public string Pass { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MobileSimCard> MobileSimCard { get; set; }
    }
}
