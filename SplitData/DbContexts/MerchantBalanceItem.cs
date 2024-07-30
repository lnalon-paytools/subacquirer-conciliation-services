namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalanceItem")]
    public partial class MerchantBalanceItem
    {
        [Key]
        public int BalanceItenId { get; set; }

        public int MerchantBalanceId { get; set; }

        public int MerchantAccountId { get; set; }

        public int SaleId { get; set; }

        public int InstallmentId { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        public virtual MerchantBalance MerchantBalance { get; set; }

        public virtual Sale Sale { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }
    }
}
