namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashbackAccountTransactionProducts
    {
        public int CashbackAccountTransactionProductsId { get; set; }

        public int CashbackProductMerchantId { get; set; }

        public int CashbackAccountTransactionId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        public bool? IsBeblueOffer { get; set; }

        public bool? IsFeatured { get; set; }

        public bool? IsPack { get; set; }

        [Required]
        [StringLength(255)]
        public string ProductAppDescription { get; set; }

        public decimal ProductValue { get; set; }

        public int? ProductQuantity { get; set; }

        public decimal? ProductCashbackTotal { get; set; }

        public decimal CashbackPercentage { get; set; }

        public decimal BeblueCashbackPercentage { get; set; }

        public decimal PercentageProvider { get; set; }

        public int? SaleId { get; set; }

        public virtual CashBackAccountTransaction CashBackAccountTransaction { get; set; }

        public virtual CashbackProductMerchant CashbackProductMerchant { get; set; }

        public virtual Merchants Merchants { get; set; }

        public virtual Product Product { get; set; }

        public virtual Sale Sale { get; set; }
    }
}
