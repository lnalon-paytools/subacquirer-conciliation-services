namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MerchantStatus
    {
        [Key]
        public int StatusId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }
    }
}
