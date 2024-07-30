namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SaleInstallment_bk
    {
        [Key]
        [Column(Order = 0)]
        public int InstallmentId { get; set; }

        public decimal? GrossAmount { get; set; }

        public decimal? NetAmount { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SaleId { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public int? InstalmentNumber { get; set; }

        public int? SaleStatusId { get; set; }

        public decimal? AntecipatedAmount { get; set; }

        public DateTime? AntecipationDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        public decimal? CashbackAmount { get; set; }
    }
}
