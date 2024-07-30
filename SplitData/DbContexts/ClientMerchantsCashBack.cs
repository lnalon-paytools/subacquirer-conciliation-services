namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsCashBack")]
    public partial class ClientMerchantsCashBack
    {
        [Key]
        public int MerchantCashBackId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Type { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        public decimal Percentage { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        public TimeSpan? StartOperation { get; set; }

        public TimeSpan? EndOperation { get; set; }

        public virtual Merchants Merchants { get; set; }
    }
}
