namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleBoleto")]
    public partial class SaleBoleto
    {
        public int SaleBoletoId { get; set; }

        [StringLength(8000)]
        public string Url { get; set; }

        [StringLength(8000)]
        public string Barcode { get; set; }

        public DateTime? ExpirationDate { get; set; }

        [StringLength(8000)]
        public string Number { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public long CaptureMethodId { get; set; }

        public int BoletoNegotiationId { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        public decimal? Amount { get; set; }

        public decimal? NetAmount { get; set; }

        public decimal? MdrAmount { get; set; }

        public DateTime? Date { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public int SaleStatusId { get; set; }

        public DateTime? BankPaymentDate { get; set; }

        [StringLength(500)]
        public string Payer { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual BoletoNegotiation BoletoNegotiation { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }
    }
}
