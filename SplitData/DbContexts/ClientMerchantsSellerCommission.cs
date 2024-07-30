namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsSellerCommission")]
    public partial class ClientMerchantsSellerCommission
    {
        [Key]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal CommissionAmount { get; set; }

        public DateTime? DateLog { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
