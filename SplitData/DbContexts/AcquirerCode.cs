namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AcquirerCode")]
    public partial class AcquirerCode
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AcquirerCode()
        {
            AcquirerCodeMcc = new HashSet<AcquirerCodeMcc>();
            AcquirerCodeTaxes = new HashSet<AcquirerCodeTaxes>();
            Sale = new HashSet<Sale>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        [StringLength(8000)]
        public string Code { get; set; }

        public int AcquirerCodeId { get; set; }

        public int? AcquirersId { get; set; }

        public int? Order { get; set; }

        public decimal? MinMonthlyPayment { get; set; }

        public decimal? MaxMonthlyPayment { get; set; }

        [StringLength(50)]
        public string Apikey { get; set; }

        public virtual Acquirer Acquirer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCodeMcc> AcquirerCodeMcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCodeTaxes> AcquirerCodeTaxes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
