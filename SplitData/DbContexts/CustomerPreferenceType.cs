namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CustomerPreferenceType")]
    public partial class CustomerPreferenceType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerPreferenceTypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string Value { get; set; }
    }
}
