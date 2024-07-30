namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentalMdrComposition")]
    public partial class RentalMdrComposition
    {
        [Key]
        public int CompositionId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public int CostCenterId { get; set; }

        public decimal? Amount { get; set; }

        public int? RentalMdrId { get; set; }

        public virtual CostCenter CostCenter { get; set; }

        public virtual RentalMdr RentalMdr { get; set; }
    }
}
