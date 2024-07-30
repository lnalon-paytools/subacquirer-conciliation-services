namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentalMdr")]
    public partial class RentalMdr
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RentalMdr()
        {
            RentalConfiguration = new HashSet<RentalConfiguration>();
            RentalMdrComposition = new HashSet<RentalMdrComposition>();
        }

        public int RentalMdrId { get; set; }

        public int TerminalModelId { get; set; }

        public decimal? Charging { get; set; }

        public decimal? Fee { get; set; }

        public decimal? Profit { get; set; }

        public decimal? ProfitPercentage { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalConfiguration> RentalConfiguration { get; set; }

        public virtual TerminalModel TerminalModel { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalMdrComposition> RentalMdrComposition { get; set; }
    }
}
