namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TerminalModel")]
    public partial class TerminalModel
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TerminalModel()
        {
            CustomerRequests = new HashSet<CustomerRequests>();
            Rental = new HashSet<Rental>();
            RentalMdr = new HashSet<RentalMdr>();
            Terminal = new HashSet<Terminal>();
        }

        public int TerminalModelId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool? Active { get; set; }

        public int TerminalManufacturerId { get; set; }

        public int? TerminalTypeId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomerRequests> CustomerRequests { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Rental> Rental { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalMdr> RentalMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Terminal> Terminal { get; set; }

        public virtual TerminalManufacturer TerminalManufacturer { get; set; }

        public virtual TerminalType TerminalType { get; set; }
    }
}
