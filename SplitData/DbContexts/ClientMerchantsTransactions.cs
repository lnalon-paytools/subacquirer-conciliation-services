namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsTransactions
    {
        public int ClientMerchantsTransactionsId { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantSubKey { get; set; }

        [Required]
        [StringLength(8000)]
        public string Currency { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        [Required]
        [StringLength(8000)]
        public string PaymentCode { get; set; }

        [StringLength(8000)]
        public string CardHolder { get; set; }

        [Required]
        [StringLength(8000)]
        public string ExpirantionDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string Bin { get; set; }

        [Required]
        [StringLength(8000)]
        public string Last4 { get; set; }

        [Required]
        [StringLength(8000)]
        public string Type { get; set; }

        public int Installments { get; set; }

        [Required]
        [StringLength(8000)]
        public string FinancialInstitution { get; set; }

        [Required]
        [StringLength(8000)]
        public string Brand { get; set; }

        [StringLength(8000)]
        public string Serial { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(200)]
        public string Autorization_code { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
