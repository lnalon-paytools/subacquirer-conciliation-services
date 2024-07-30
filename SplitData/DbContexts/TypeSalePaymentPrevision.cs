namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypeSalePaymentPrevision")]
    public partial class TypeSalePaymentPrevision
    {
        public int TypeSalePaymentPrevisionId { get; set; }

        [Required]
        [StringLength(100)]
        public string TypeSale { get; set; }

        public int PaymentPrevision { get; set; }
    }
}
