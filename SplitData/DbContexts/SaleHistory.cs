namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleHistory")]
    public partial class SaleHistory
    {
        public int SaleHistoryId { get; set; }

        public int SaleId { get; set; }

        public int SaleStatusId { get; set; }

        public DateTime? UpdateTime { get; set; }
    }
}
