namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AcquirerMerchantCode")]
    public partial class AcquirerMerchantCode
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AcquirerMerchantCode()
        {
            PaymentGatewayTransaction = new HashSet<PaymentGatewayTransaction>();
            Sale = new HashSet<Sale>();
        }

        public int AcquirerMerchantCodeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        [Required]
        [StringLength(8000)]
        public string Logical { get; set; }

        [StringLength(8000)]
        public string MccCode { get; set; }

        public int? AcquirersId { get; set; }

        public int? PaymentGatewayId { get; set; }

        public virtual Acquirer Acquirer { get; set; }

        public virtual PaymentGateway PaymentGateway { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }
    }
}
