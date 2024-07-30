namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeNotifications
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string Action { get; set; }

        [Required]
        [StringLength(255)]
        public string Source { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpirationDate { get; set; }

        public int TradeRepresentativeGroupId { get; set; }

        public Guid Id { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
