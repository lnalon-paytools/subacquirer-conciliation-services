namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleWithoutECInstallment")]
    public partial class SaleWithoutECInstallment
    {
        [Key]
        public int InstallmentId { get; set; }

        public decimal? GrossAmount { get; set; }

        public decimal? NetAmount { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public int? InstalmentNumber { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        public decimal? AntecipatedAmount { get; set; }

        public DateTime? AntecipationDate { get; set; }

        public int SaleStatusId { get; set; }

        public int SaleWithoutECId { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }

        public virtual SaleWithoutEC SaleWithoutEC { get; set; }
    }
}
