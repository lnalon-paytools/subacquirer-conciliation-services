namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Product")]
    public partial class Product
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product()
        {
            CashbackAccountTransactionProducts = new HashSet<CashbackAccountTransactionProducts>();
            CashbackProductMerchant = new HashSet<CashbackProductMerchant>();
        }

        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string AppDescription { get; set; }

        [Required]
        [StringLength(25)]
        public string POSDescription { get; set; }

        [StringLength(500)]
        public string ProductDescription { get; set; }

        [StringLength(255)]
        public string Category { get; set; }

        [StringLength(1000)]
        public string Thumbnail { get; set; }

        public bool? IsActive { get; set; }

        [StringLength(150)]
        public string ProductSKU { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProductMerchant> CashbackProductMerchant { get; set; }
    }
}
