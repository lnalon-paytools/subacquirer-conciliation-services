namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CustomerPreferences
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(40)]
        public string PreferenceTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Value { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
