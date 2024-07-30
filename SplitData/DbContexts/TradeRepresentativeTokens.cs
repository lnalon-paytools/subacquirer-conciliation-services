namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeTokens
    {
        [Key]
        public int TradeRepresentativeTokenId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public int TradeRepresentativeTokenTypeId { get; set; }

        [Required]
        [StringLength(255)]
        public string Token { get; set; }

        [Required]
        [StringLength(255)]
        public string RequestIp { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresIn { get; set; }

        public bool IsSuccessful { get; set; }

        [Required]
        [StringLength(255)]
        public string RequestIpSuccessful { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        public virtual TradeRepresentativeTokenTypes TradeRepresentativeTokenTypes { get; set; }
    }
}
