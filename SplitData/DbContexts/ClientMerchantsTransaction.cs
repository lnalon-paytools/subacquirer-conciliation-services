namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsTransaction")]
    public partial class ClientMerchantsTransaction
    {
        public int ClientMerchantsTransactionId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal? Amount { get; set; }

        [StringLength(8000)]
        public string TransactionId { get; set; }

        [StringLength(8000)]
        public string AutorizeCodeId { get; set; }

        public decimal? TaxAmount { get; set; }

        public decimal? ServiceAmount { get; set; }

        public DateTime? Date { get; set; }

        public int? FlagId { get; set; }

        public int? ClientMerchantsTerminalsId { get; set; }

        [StringLength(8000)]
        public string OperationCode { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual ClientMerchantsTerminals ClientMerchantsTerminals { get; set; }

        public virtual Flags Flags { get; set; }
    }
}
