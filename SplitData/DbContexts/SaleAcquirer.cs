namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleAcquirer")]
    public partial class SaleAcquirer
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SaleAcquirer()
        {
            Sale = new HashSet<Sale>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        public int SaleAcquirerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string AcquirerTransactionKey { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(8000)]
        public string Tid { get; set; }

        public int BrandId { get; set; }

        [StringLength(8000)]
        public string StatusReason { get; set; }

        public decimal? Amount { get; set; }

        public decimal? NetAmount { get; set; }

        public decimal? Fee { get; set; }

        public decimal? AntecipationFee { get; set; }

        [StringLength(8000)]
        public string SerialNumber { get; set; }

        public bool GenerateSale { get; set; }

        public int InstallmentQtd { get; set; }

        public int AcquirersId { get; set; }

        [StringLength(8000)]
        public string Mid { get; set; }

        [StringLength(8000)]
        public string CaptureMethod { get; set; }

        public virtual Acquirer Acquirer { get; set; }

        public virtual Brand Brand { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
