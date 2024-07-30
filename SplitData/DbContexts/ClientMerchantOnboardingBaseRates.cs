namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingBaseRates
    {
        [Key]
        public Guid BaseRateId { get; set; }

        public decimal AutomaticAntecipationRate { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal MinimumDebit { get; set; }

        public decimal MinimumPix { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
