namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LogicalNumber")]
    public partial class LogicalNumber
    {
        public int LogicalNumberId { get; set; }

        [Required]
        [StringLength(15)]
        public string Code { get; set; }

        public bool Active { get; set; }

        public DateTime RegisterDate { get; set; }
    }
}
