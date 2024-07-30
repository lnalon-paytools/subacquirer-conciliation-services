namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantPaymentOperation")]
    public partial class MerchantPaymentOperation
    {
        [Key]
        public int OperationId { get; set; }

        public Guid AccountID { get; set; }

        public decimal Amount { get; set; }

        public decimal NetAmount { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(10)]
        public string SourceBankId { get; set; }

        public int? QtdTransactions { get; set; }

        [StringLength(8000)]
        public string LotNumber { get; set; }

        [StringLength(8000)]
        public string Status { get; set; }

        public int PaymentOperationId { get; set; }

        [StringLength(128)]
        public string Situation { get; set; }

        public bool? Sucess { get; set; }

        public DateTime? SucessDate { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual MerchantBankAccount MerchantBankAccount { get; set; }

        public virtual PaymentOperation PaymentOperation { get; set; }
    }
}
