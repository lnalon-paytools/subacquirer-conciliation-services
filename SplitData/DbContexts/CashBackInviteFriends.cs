namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashBackInviteFriends
    {
        public int CashBackInviteFriendsId { get; set; }

        public int CashBackInviteId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public virtual CashBackInvites CashBackInvites { get; set; }
    }
}
