namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransactionMerchant")]
    public partial class CashBackAccountTransactionMerchant
    {
        public int CashBackAccountTransactionMerchantId { get; set; }

        public int? CashBackAccountTransactionId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(128)]
        public string SellerId { get; set; }

        public virtual CashBackAccountTransaction CashBackAccountTransaction { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
