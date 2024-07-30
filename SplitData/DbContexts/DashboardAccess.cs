namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DashboardAccess")]
    public partial class DashboardAccess
    {
        [Key]
        public int AccessId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Password { get; set; }

        [Required]
        [StringLength(8000)]
        public string Salt { get; set; }

        public bool Active { get; set; }

        public bool Add { get; set; }

        public bool? Delete { get; set; }

        public bool Search { get; set; }

        public bool Export { get; set; }

        public bool Edit { get; set; }

        public DateTime LastLogin { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
