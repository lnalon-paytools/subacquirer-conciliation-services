namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class GatewayStatus
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public GatewayStatus()
        {
            PaymentGatewayTransaction = new HashSet<PaymentGatewayTransaction>();
            Sale = new HashSet<Sale>();
            SaleSplits = new HashSet<SaleSplits>();
        }

        public int GatewayStatusId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        public int PaymentGatewayId { get; set; }

        [StringLength(8000)]
        public string PaymentGatewayCode { get; set; }

        [StringLength(8000)]
        public string Color { get; set; }

        public virtual PaymentGateway PaymentGateway { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }
    }
}
