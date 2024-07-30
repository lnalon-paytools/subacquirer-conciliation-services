namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeBankAccounts
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeBankAccounts()
        {
            TradeRepresentativePayments = new HashSet<TradeRepresentativePayments>();
        }

        [Key]
        public Guid TradeRepresentativeBankAccountId { get; set; }

        [StringLength(10)]
        public string BankId { get; set; }

        [StringLength(100)]
        public string Agency { get; set; }

        [StringLength(100)]
        public string Account { get; set; }

        [Required]
        [StringLength(100)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string PixKey { get; set; }

        public int? TradeRepresentativeBankAccountTypeId { get; set; }

        public bool IsDefault { get; set; }

        public int? TradeRepresentativeId { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }

        public virtual TradeRepresentativeBankAccountTypes TradeRepresentativeBankAccountTypes { get; set; }
    }
}
