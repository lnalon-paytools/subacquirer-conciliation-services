namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardRequestData")]
    public partial class OnboardRequestData
    {
        public int OnboardRequestDataId { get; set; }

        public int OnboardRequestId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Value { get; set; }

        public virtual OnboardRequest OnboardRequest { get; set; }
    }
}
