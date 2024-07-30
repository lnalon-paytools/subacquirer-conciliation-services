namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PaymentOperation")]
    public partial class PaymentOperation
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PaymentOperation()
        {
            MerchantPaymentOperation = new HashSet<MerchantPaymentOperation>();
        }

        public int PaymentOperationId { get; set; }

        public bool? Send { get; set; }

        [StringLength(8000)]
        public string FileName { get; set; }

        [StringLength(8000)]
        public string SendFileBlobUri { get; set; }

        [StringLength(8000)]
        public string ReturnFileBlobUri { get; set; }

        public int? QtdTransactions { get; set; }

        public DateTime CreateDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPaymentOperation> MerchantPaymentOperation { get; set; }
    }
}
