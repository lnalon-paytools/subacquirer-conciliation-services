namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MdrComposition")]
    public partial class MdrComposition
    {
        public int MdrCompositionId { get; set; }

        public int CostCenterId { get; set; }

        public int MdrId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public decimal? Amount { get; set; }

        public virtual CostCenter CostCenter { get; set; }

        public virtual Mdr Mdr { get; set; }
    }
}
