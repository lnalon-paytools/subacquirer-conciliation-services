namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentalRange")]
    public partial class RentalRange
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RentalRange()
        {
            RentEstablishments = new HashSet<RentEstablishments>();
        }

        public int RentalRangeId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        public decimal? MinimumVolumeAmount { get; set; }

        public decimal? MaximumVolumeAmount { get; set; }

        public decimal RentAmount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentEstablishments> RentEstablishments { get; set; }
    }
}
