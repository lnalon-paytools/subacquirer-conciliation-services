namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantLink")]
    public partial class ClientMerchantLink
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantLink()
        {
            Sale = new HashSet<Sale>();
        }

        public Guid ClientMerchantLinkId { get; set; }

        public decimal? Amount { get; set; }

        public DateTime? ExpirationAt { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public decimal? Fee { get; set; }

        [Required]
        [StringLength(8000)]
        public string LinkUrl { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        public decimal? AmountPaid { get; set; }

        public bool? IsPaid { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? Installment { get; set; }

        [StringLength(8000)]
        public string CustomerName { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }
    }
}
