namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashbackInviteLinkCustomers
    {
        public int CashbackInviteLinkCustomersId { get; set; }

        public DateTime? RegisterDate { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public int CashbackInviteLinkBaseId { get; set; }

        [StringLength(8000)]
        public string Referer { get; set; }

        public virtual CashbackInviteLink CashbackInviteLink { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
