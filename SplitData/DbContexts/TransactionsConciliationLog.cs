namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TransactionsConciliationLog")]
    public partial class TransactionsConciliationLog
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public DateTime ConciliationDate { get; set; }

        public int? InstallmentId { get; set; }

        public int? InstallmentNumber { get; set; }

        public virtual Sale Sale { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }
    }
}
