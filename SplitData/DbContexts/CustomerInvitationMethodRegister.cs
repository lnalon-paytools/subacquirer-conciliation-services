namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CustomerInvitationMethodRegister")]
    public partial class CustomerInvitationMethodRegister
    {
        public int CustomerInvitationMethodRegisterId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(255)]
        public string InvitationMethod { get; set; }

        public DateTime InvitationDate { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
