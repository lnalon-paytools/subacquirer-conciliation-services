namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashBackInvites
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackInvites()
        {
            CashBackInviteFriends = new HashSet<CashBackInviteFriends>();
            CashbackInviteRedeem = new HashSet<CashbackInviteRedeem>();
        }

        [Key]
        public int CashBackInviteId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Invitelink { get; set; }

        public int LeftInvites { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public int? CashbackInviteLinkBaseId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackInviteFriends> CashBackInviteFriends { get; set; }

        public virtual CashbackInviteLink CashbackInviteLink { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackInviteRedeem> CashbackInviteRedeem { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
