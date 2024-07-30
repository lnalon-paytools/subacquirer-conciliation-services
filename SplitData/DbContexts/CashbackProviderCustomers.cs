namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashbackProviderCustomers
    {
        public int CashbackProviderCustomersId { get; set; }

        public bool IsActive { get; set; }

        [Required]
        [StringLength(8000)]
        public string Pin { get; set; }

        [StringLength(8000)]
        public string PinFingerprint { get; set; }

        public byte[] ProfilePicture { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public int CashbackProviderId { get; set; }

        [StringLength(8000)]
        public string CurrentDevice { get; set; }

        [StringLength(8000)]
        public string Invitelink { get; set; }

        public int? LeftInvites { get; set; }

        public virtual CashbackProvider CashbackProvider { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
