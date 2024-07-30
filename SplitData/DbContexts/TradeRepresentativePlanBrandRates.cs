namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativePlanBrandRates
    {
        [Key]
        public int TradeRepresentativePlanBrandRateId { get; set; }

        public int TradeRepresentativePlanId { get; set; }

        public int BrandId { get; set; }

        public int ProfileId { get; set; }

        public decimal Rate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }

        public virtual TradeRepresentativePlans TradeRepresentativePlans { get; set; }
    }
}
