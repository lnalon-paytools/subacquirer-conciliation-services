namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Currency")]
    public partial class Currency
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Currency()
        {
            CashBackAccount = new HashSet<CashBackAccount>();
            CashbackProvider = new HashSet<CashbackProvider>();
        }

        public int CurrencyId { get; set; }

        [StringLength(50)]
        public string Code { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(8000)]
        public string Symbol { get; set; }

        [StringLength(8000)]
        public string Icon { get; set; }

        public bool? Default { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccount> CashBackAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProvider> CashbackProvider { get; set; }
    }
}
