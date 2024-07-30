namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransactionParcelUnregistered")]
    public partial class CashBackAccountTransactionParcelUnregistered
    {
        [Key]
        public int CashBackAccountTransactionParcelId { get; set; }

        public int InstallmentNumber { get; set; }

        public DateTime Date { get; set; }

        public decimal CashbackValue { get; set; }

        public bool? Charged { get; set; }

        public int? CashBackAccountTransactionId { get; set; }

        public bool HasHighlight { get; set; }

        public decimal? Amount { get; set; }

        public virtual CashBackAccountTransactionUnregistered CashBackAccountTransactionUnregistered { get; set; }
    }
}
