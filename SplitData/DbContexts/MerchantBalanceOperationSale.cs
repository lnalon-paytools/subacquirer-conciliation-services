namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalanceOperationSale")]
    public partial class MerchantBalanceOperationSale
    {
        [Key]
        public int OperationSaleId { get; set; }

        public int BalanceOperationId { get; set; }

        public int SaleId { get; set; }

        public int? InstallmentId { get; set; }

        public virtual MerchantBalanceOperation MerchantBalanceOperation { get; set; }

        public virtual Sale Sale { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }
    }
}
