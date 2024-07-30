namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackInviteRedeem")]
    public partial class CashbackInviteRedeem
    {
        [Key]
        [StringLength(8000)]
        public string TaxId { get; set; }

        public int CashBackInviteId { get; set; }

        public DateTime? RegisterDate { get; set; }

        public DateTime? RedeemDate { get; set; }

        public virtual CashBackInvites CashBackInvites { get; set; }
    }
}
