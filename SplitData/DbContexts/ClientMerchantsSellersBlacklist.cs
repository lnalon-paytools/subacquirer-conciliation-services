namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsSellersBlacklist")]
    public partial class ClientMerchantsSellersBlacklist
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CMSBlacklistId { get; set; }

        [Key]
        [Column(Order = 0)]
        public string CustomerId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime FirstRegistered { get; set; }

        public DateTime LastSell { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
