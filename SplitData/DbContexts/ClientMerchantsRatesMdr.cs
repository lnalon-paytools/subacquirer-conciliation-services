namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsRatesMdr")]
    public partial class ClientMerchantsRatesMdr
    {
        public int Id { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(50)]
        public string Modality { get; set; }

        public decimal OptionVisa { get; set; }

        public decimal OptionMaster { get; set; }

        public decimal OptionElo { get; set; }

        public decimal OptionHipercard { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
