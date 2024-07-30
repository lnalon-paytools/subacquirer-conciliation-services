namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Rental")]
    public partial class Rental
    {
        public int RentalId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? ExemptionDays { get; set; }

        public DateTime ActivationDate { get; set; }

        public DateTime? DeactivationDate { get; set; }

        public bool? Active { get; set; }

        public decimal RentAmount { get; set; }

        public int TerminalModelId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual TerminalModel TerminalModel { get; set; }
    }
}
