namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AcquirerHostResponse")]
    public partial class AcquirerHostResponse
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AcquirerHostResponse()
        {
            PaymentGatewayTransaction = new HashSet<PaymentGatewayTransaction>();
        }

        public int Id { get; set; }

        [Required]
        [StringLength(512)]
        public string Code { get; set; }

        [Required]
        [StringLength(512)]
        public string Description { get; set; }

        public int AcquirerId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }
    }
}
