namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantWorkingHours
    {
        public int Id { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(20)]
        public string Day { get; set; }

        [Required]
        [StringLength(8)]
        public string OpeningTime { get; set; }

        [Required]
        [StringLength(8)]
        public string ClosingTime { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
