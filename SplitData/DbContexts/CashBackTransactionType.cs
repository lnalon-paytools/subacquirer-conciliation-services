namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackTransactionType")]
    public partial class CashBackTransactionType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackTransactionType()
        {
            CashBackAccountTransaction = new HashSet<CashBackAccountTransaction>();
            CashBackAccountTransactionUnregistered = new HashSet<CashBackAccountTransactionUnregistered>();
            CashbackInviteLink = new HashSet<CashbackInviteLink>();
        }

        [StringLength(15)]
        public string CashBackTransactionTypeId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public decimal? AdditionalValue { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransaction> CashBackAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionUnregistered> CashBackAccountTransactionUnregistered { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackInviteLink> CashbackInviteLink { get; set; }
    }
}
