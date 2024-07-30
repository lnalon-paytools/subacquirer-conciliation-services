namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransaction")]
    public partial class CashBackAccountTransaction
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackAccountTransaction()
        {
            CashBackAccountTransactionData = new HashSet<CashBackAccountTransactionData>();
            CashBackAccountTransactionMerchant = new HashSet<CashBackAccountTransactionMerchant>();
            CashBackAccountTransactionParcel = new HashSet<CashBackAccountTransactionParcel>();
            CashbackAccountTransactionProducts = new HashSet<CashbackAccountTransactionProducts>();
            CashbackSurveySent = new HashSet<CashbackSurveySent>();
        }

        public int CashBackAccountTransactionId { get; set; }

        public int CashBackAccounttId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public decimal? DebitAmount { get; set; }

        public decimal? DayBalance { get; set; }

        public decimal? AccountBalance { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(36)]
        public string OperationCode { get; set; }

        [Required]
        [StringLength(15)]
        public string CashBackTransactionTypeId { get; set; }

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

        public virtual CashBackAccount CashBackAccount { get; set; }

        public virtual CashBackTransactionType CashBackTransactionType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionData> CashBackAccountTransactionData { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionMerchant> CashBackAccountTransactionMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionParcel> CashBackAccountTransactionParcel { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }

        public virtual CashbackAccountTransactionRating CashbackAccountTransactionRating { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveySent> CashbackSurveySent { get; set; }
    }
}
