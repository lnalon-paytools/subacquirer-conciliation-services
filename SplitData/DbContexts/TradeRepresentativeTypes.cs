namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeTypes
    {
        [Key]
        public int TradeRepresentativeTypeId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        public int Code { get; set; }
    }
}
