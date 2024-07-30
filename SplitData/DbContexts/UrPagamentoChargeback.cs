namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UrPagamentoChargeback")]
    public partial class UrPagamentoChargeback
    {
        public int UrPagamentoChargebackId { get; set; }

        public int? UrPagamentosId { get; set; }

        public int InstallmentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual UrPagamentos UrPagamentos { get; set; }
    }
}
