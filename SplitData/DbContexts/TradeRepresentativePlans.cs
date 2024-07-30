namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativePlans
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativePlans()
        {
            TradeRepresentative = new HashSet<TradeRepresentative>();
            TradeRepresentativePlanBrandRates = new HashSet<TradeRepresentativePlanBrandRates>();
        }

        [Key]
        public int TradeRepresentativePlanId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal ProfitRate { get; set; }

        public decimal AntecipationProfitRate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public decimal AntecipationCost { get; set; }

        public decimal AntecipationCostProfit { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentative> TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePlanBrandRates> TradeRepresentativePlanBrandRates { get; set; }
    }
}
