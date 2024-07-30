namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UrParcelas
    {
        public int UrParcelasId { get; set; }

        public int UrPagamentosId { get; set; }

        public int IdParcela { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual UrPagamentos UrPagamentos { get; set; }
    }
}
