namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsTags
    {
        public int ClientMerchantsTagsId { get; set; }

        public int? CashBackMerchantsTagsId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual CashBackMerchantsTags CashBackMerchantsTags { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
