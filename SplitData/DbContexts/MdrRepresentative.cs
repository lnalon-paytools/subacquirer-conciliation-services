namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MdrRepresentative")]
    public partial class MdrRepresentative
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MdrRepresentative()
        {
            MdrNegotiation = new HashSet<MdrNegotiation>();
        }

        public int MdrRepresentativeId { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Rate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? FlatRate { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Discount { get; set; }

        public int? ProfileId { get; set; }

        public int? BrandId { get; set; }

        public int? MdrId { get; set; }

        public int? DaysToPay { get; set; }

        public bool? Active { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? Enddate { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual Mdr Mdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MdrNegotiation> MdrNegotiation { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
