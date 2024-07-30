namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AppsCaptureType")]
    public partial class AppsCaptureType
    {
        public int AppsCaptureTypeId { get; set; }

        public int AppsId { get; set; }

        public long CaptureMethodId { get; set; }

        public decimal? CashbackTransactionCost { get; set; }

        public decimal? CashbackTransactionSpread { get; set; }

        public virtual Apps Apps { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }
    }
}
