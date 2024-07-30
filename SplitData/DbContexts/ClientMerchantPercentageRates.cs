namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantPercentageRates
    {
        public int Id { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public bool Active { get; set; }

        public double Antecipation { get; set; }

        public double PercentageTaxRate { get; set; }

        public double PercentageCommissionMdr { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? EndDate { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
