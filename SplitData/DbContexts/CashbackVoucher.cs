namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackVoucher")]
    public partial class CashbackVoucher
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackVoucher()
        {
            CashbackVoucherCustomer = new HashSet<CashbackVoucherCustomer>();
        }

        public int CashbackVoucherId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        public bool Active { get; set; }

        public bool Expired { get; set; }

        public decimal Value { get; set; }

        public DateTime CreateDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string Type { get; set; }

        public byte[] Thumbnail { get; set; }

        public DateTime ExpirationDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [StringLength(8000)]
        public string FooterDescription { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int Available { get; set; }

        public decimal? BeblueValue { get; set; }

        public decimal? EstablishimentValue { get; set; }

        public bool ShowInWebsite { get; set; }

        public bool IsHighlight { get; set; }

        public DateTime? WebsiteShowDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackVoucherCustomer> CashbackVoucherCustomer { get; set; }
    }
}
