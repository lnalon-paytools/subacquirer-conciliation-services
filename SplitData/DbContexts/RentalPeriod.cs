namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RentalPeriod")]
    public partial class RentalPeriod
    {
        public int RentalPeriodId { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }
    }
}
