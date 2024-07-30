namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantPaymentPeriod")]
    public partial class MerchantPaymentPeriod
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantPaymentPeriod()
        {
            MerchantPayment = new HashSet<MerchantPayment>();
        }

        [Key]
        public int PaymentPeriodId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPayment> MerchantPayment { get; set; }
    }
}
