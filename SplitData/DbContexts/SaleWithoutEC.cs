namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleWithoutEC")]
    public partial class SaleWithoutEC
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SaleWithoutEC()
        {
            SaleWithoutECInstallment = new HashSet<SaleWithoutECInstallment>();
        }

        public int SaleWithoutECId { get; set; }

        [Required]
        [StringLength(8000)]
        public string TerminalNsu { get; set; }

        public decimal Amount { get; set; }

        public decimal? NetAmount { get; set; }

        public DateTime TransactionDate { get; set; }

        public int BrandId { get; set; }

        public int AcquirersId { get; set; }

        public int SaleTypeId { get; set; }

        public int SaleStatusId { get; set; }

        public int InstallmentQtd { get; set; }

        [StringLength(8000)]
        public string TerminalSerial { get; set; }

        public virtual Acquirer Acquirer { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }

        public virtual SaleType SaleType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleWithoutECInstallment> SaleWithoutECInstallment { get; set; }
    }
}
