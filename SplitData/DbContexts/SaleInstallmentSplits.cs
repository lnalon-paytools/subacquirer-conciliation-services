namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SaleInstallmentSplits
    {
        [Key]
        public int InstallmentSplitId { get; set; }

        public int InstallmentId { get; set; }

        public int SaleSplitId { get; set; }

        public DateTime PrevisionPaymentDate { get; set; }

        public decimal GrossAmount { get; set; }

        public decimal NetAmount { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public int InstalmentNumber { get; set; }

        public int SaleStatusId { get; set; }

        public decimal? AntecipatedAmount { get; set; }

        public DateTime? AntecipationDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        public decimal? CashbackAmount { get; set; }

        public string AuthorizationCode { get; set; }

        public string nsu { get; set; }

        public DateTime? AcquirerPrevisionDate { get; set; }

        public decimal? AcquirerAntecipatedAmount { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual SaleSplits SaleSplits { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }
    }
}
