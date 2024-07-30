namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsProductTaxes
    {
        public int ClientMerchantsProductTaxesId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Type { get; set; }

        public int InstallmentsIni { get; set; }

        public int InstallmentsMax { get; set; }

        public decimal Percentage { get; set; }

        public int ClientMerchantsProductsId { get; set; }

        public virtual ClientMerchantsProducts ClientMerchantsProducts { get; set; }
    }
}
