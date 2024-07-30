namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ActingStates
    {
        public int Id { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(50)]
        public string State { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
