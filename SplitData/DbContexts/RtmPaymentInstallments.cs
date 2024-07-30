namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmPaymentInstallments
    {
        [Key]
        public int RtmPaymentInstallmentId { get; set; }

        public int RtmPaymentId { get; set; }

        public int InstallmentId { get; set; }

        public int SaleId { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual RtmPayments RtmPayments { get; set; }

        public virtual Sale Sale { get; set; }
    }
}
