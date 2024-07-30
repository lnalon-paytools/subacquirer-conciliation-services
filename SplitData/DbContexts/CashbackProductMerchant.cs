namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackProductMerchant")]
    public partial class CashbackProductMerchant
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackProductMerchant()
        {
            CashbackAccountTransactionProducts = new HashSet<CashbackAccountTransactionProducts>();
        }

        public int CashbackProductMerchantId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        public int Quantity { get; set; }

        public decimal Value { get; set; }

        public decimal CashbackPercentage { get; set; }

        public decimal BeblueCashbackPercentage { get; set; }

        public decimal PercentageProvider { get; set; }

        public bool? Soldout { get; set; }

        public bool? IsBeblueOffer { get; set; }

        public bool? IsFeatured { get; set; }

        public bool? IsPack { get; set; }

        [StringLength(100)]
        public string ListTag { get; set; }

        public bool? IsLocalConsume { get; set; }

        public int? MaxPerClient { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime? RegisterDate { get; set; }

        public DateTime? ExpirationDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }

        public virtual Merchants Merchants { get; set; }

        public virtual Product Product { get; set; }
    }
}
