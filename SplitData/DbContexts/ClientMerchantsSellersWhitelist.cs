namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsSellersWhitelist")]
    public partial class ClientMerchantsSellersWhitelist
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CMSWhitelistId { get; set; }

        [Key]
        [Column(Order = 0)]
        public string CustomerId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime AddedToList { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
