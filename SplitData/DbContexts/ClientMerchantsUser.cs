namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsUser")]
    public partial class ClientMerchantsUser
    {
        [StringLength(8000)]
        public string Email { get; set; }

        [StringLength(8000)]
        public string Password { get; set; }

        public bool SendEmail { get; set; }

        [StringLength(8000)]
        public string Access { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int ClientMerchantsUserId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
