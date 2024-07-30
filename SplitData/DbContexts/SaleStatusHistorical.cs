namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleStatusHistorical")]
    public partial class SaleStatusHistorical
    {
        [Key]
        public int HistoricalId { get; set; }

        public int SaleId { get; set; }

        public int SaleStatusId { get; set; }

        public DateTime? UpdateTime { get; set; }

        public int? InstallmentId { get; set; }

        [StringLength(300)]
        public string Description { get; set; }

        public virtual Sale Sale { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }
    }
}
