namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BankFileConfiguration")]
    public partial class BankFileConfiguration
    {
        public int BankFileConfigurationId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? FinishDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string ConfiguratedBy { get; set; }

        [Required]
        [StringLength(8000)]
        public string FirstCuttingLiquidation { get; set; }

        [Required]
        [StringLength(8000)]
        public string SecondCuttingLiquidationAndAntecipation { get; set; }

        public int? BankAccountDefaultId { get; set; }

        [StringLength(8000)]
        public string ZipCode { get; set; }

        [StringLength(8000)]
        public string State { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        [StringLength(8000)]
        public string Neighborhood { get; set; }

        [StringLength(8000)]
        public string Complement { get; set; }

        [StringLength(8000)]
        public string StreetNumber { get; set; }

        [StringLength(8000)]
        public string Street { get; set; }

        public virtual BankAccount BankAccount { get; set; }
    }
}
