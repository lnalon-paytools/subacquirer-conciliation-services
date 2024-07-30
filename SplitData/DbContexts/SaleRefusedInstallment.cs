namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleRefusedInstallment")]
    public partial class SaleRefusedInstallment
    {
        [Key]
        public int InstallmentId { get; set; }

        public decimal? GrossAmount { get; set; }

        public decimal? NetAmount { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        public int SaleRefusedId { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public int? InstalmentNumber { get; set; }

        public int? SaleStatusId { get; set; }

        public decimal? AntecipatedAmount { get; set; }

        public DateTime? AntecipationDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        public decimal? CashbackAmount { get; set; }

        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        [StringLength(8000)]
        public string Nsu { get; set; }

        public DateTime? AcquirerPrevisionDate { get; set; }

        public decimal? AcquirerAntecipatedAmount { get; set; }

        public decimal TradeGroupAmount { get; set; }

        public int? TradeGroupStatusId { get; set; }

        public decimal TradeGroupAntecipatedAmount { get; set; }

        public DateTime? TradeGrpoupPrevisionPaymentDate { get; set; }

        public DateTime? TradeGrpoupPaymentDate { get; set; }

        public decimal TradeGroupAmountComission { get; set; }

        public virtual SaleRefused SaleRefused { get; set; }
    }
}
