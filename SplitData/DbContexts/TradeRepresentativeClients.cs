namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeClients
    {
        [Key]
        public int TradeRepresentativeClientId { get; set; }

        public DateTime CreatedDate { get; set; }

        public int TradeRepresentativeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime? FinishDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }
    }
}
