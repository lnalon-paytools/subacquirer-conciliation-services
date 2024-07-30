namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsCurrentAccount")]
    public partial class ClientMerchantsCurrentAccount
    {
        [Required]
        [StringLength(8000)]
        public string Bank { get; set; }

        [Required]
        [StringLength(8000)]
        public string Agency { get; set; }

        [Required]
        [StringLength(8000)]
        public string Number { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int ClientMerchantsCurrentAccountId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
