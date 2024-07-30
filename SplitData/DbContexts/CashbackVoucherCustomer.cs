namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackVoucherCustomer")]
    public partial class CashbackVoucherCustomer
    {
        public int CashbackVoucherCustomerId { get; set; }

        public int CashbackVoucherId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public bool Utilized { get; set; }

        public DateTime? UtilizedDate { get; set; }

        public DateTime? AddDate { get; set; }

        [StringLength(8000)]
        public string OperationCode { get; set; }

        public virtual CashbackVoucher CashbackVoucher { get; set; }

        public virtual Customers Customers { get; set; }
    }
}
