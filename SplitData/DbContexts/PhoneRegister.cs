namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PhoneRegister")]
    public partial class PhoneRegister
    {
        [Key]
        public int RegisterId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public DateTime ConfirmedDateTime { get; set; }

        public DateTime? DesactivationDateTime { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
