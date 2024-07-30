namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Acquirer")]
    public partial class Acquirer
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Acquirer()
        {
            AcquirerCode = new HashSet<AcquirerCode>();
            AcquirerMerchantCode = new HashSet<AcquirerMerchantCode>();
            PaymentGatewayTransaction = new HashSet<PaymentGatewayTransaction>();
            Sale = new HashSet<Sale>();
            SaleAcquirer = new HashSet<SaleAcquirer>();
            SaleSplits = new HashSet<SaleSplits>();
            SaleWithoutEC = new HashSet<SaleWithoutEC>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AcquirersId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        public bool Active { get; set; }

        public int TimeZoneId { get; set; }

        [StringLength(8000)]
        public string Icon { get; set; }

        [StringLength(8000)]
        public string Url { get; set; }

        [StringLength(10)]
        public string Color { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerCode> AcquirerCode { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AcquirerMerchantCode> AcquirerMerchantCode { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleAcquirer> SaleAcquirer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleWithoutEC> SaleWithoutEC { get; set; }
    }
}
