namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BoletoMdr")]
    public partial class BoletoMdr
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BoletoMdr()
        {
            BoletoNegotiation = new HashSet<BoletoNegotiation>();
        }

        public int BoletoMdrId { get; set; }

        public decimal? PercentageRate { get; set; }

        public decimal? FlatRate { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        public int? DaysToPay { get; set; }

        public int MccId { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual Mcc Mcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BoletoNegotiation> BoletoNegotiation { get; set; }
    }
}
