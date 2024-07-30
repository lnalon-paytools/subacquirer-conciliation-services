namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransactionUnregistered")]
    public partial class CashBackAccountTransactionUnregistered
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackAccountTransactionUnregistered()
        {
            CashBackAccountTransactionDataUnregistered = new HashSet<CashBackAccountTransactionDataUnregistered>();
            CashBackAccountTransactionParcelUnregistered = new HashSet<CashBackAccountTransactionParcelUnregistered>();
        }

        [Key]
        public int CashBackAccountTransactionId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        public decimal? DebitAmount { get; set; }

        public decimal? DayBalance { get; set; }

        public decimal? AccountBalance { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(8000)]
        public string OperationCode { get; set; }

        public decimal? DebitBalance { get; set; }

        public decimal? CrediCardDebit { get; set; }

        [StringLength(8000)]
        public string CashBackId { get; set; }

        public int? InstallmentQtd { get; set; }

        public decimal? CashbackAmount { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        [StringLength(8000)]
        public string NatureOperation { get; set; }

        public decimal? CashbackReceived { get; set; }

        public bool Completed { get; set; }

        [Required]
        [StringLength(15)]
        public string CashBackTransactionTypeId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionDataUnregistered> CashBackAccountTransactionDataUnregistered { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionParcelUnregistered> CashBackAccountTransactionParcelUnregistered { get; set; }

        public virtual CashBackTransactionType CashBackTransactionType { get; set; }
    }
}
