namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccount")]
    public partial class CashBackAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackAccount()
        {
            CashBackAccountTransaction = new HashSet<CashBackAccountTransaction>();
        }

        [Key]
        public int CashBackAccounttId { get; set; }

        public int CurrencyId { get; set; }

        public decimal WaitingFunds { get; set; }

        public decimal? Available { get; set; }

        public decimal Transferred { get; set; }

        [StringLength(128)]
        public string CustomerId { get; set; }

        public decimal LockedFunds { get; set; }

        public virtual Customers Customers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransaction> CashBackAccountTransaction { get; set; }

        public virtual Currency Currency { get; set; }
    }
}
