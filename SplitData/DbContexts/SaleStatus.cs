namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SaleStatus
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SaleStatus()
        {
            Sale = new HashSet<Sale>();
            SaleBoleto = new HashSet<SaleBoleto>();
            SaleInstallment = new HashSet<SaleInstallment>();
            SaleInstallment1 = new HashSet<SaleInstallment>();
            SaleInstallmentSplits = new HashSet<SaleInstallmentSplits>();
            SaleSplits = new HashSet<SaleSplits>();
            SaleStatusHistorical = new HashSet<SaleStatusHistorical>();
            SaleWithoutEC = new HashSet<SaleWithoutEC>();
            SaleWithoutECInstallment = new HashSet<SaleWithoutECInstallment>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleStatusId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleBoleto> SaleBoleto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleInstallment> SaleInstallment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleInstallment> SaleInstallment1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleInstallmentSplits> SaleInstallmentSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleStatusHistorical> SaleStatusHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleWithoutEC> SaleWithoutEC { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleWithoutECInstallment> SaleWithoutECInstallment { get; set; }
    }
}
