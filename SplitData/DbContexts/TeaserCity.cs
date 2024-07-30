namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TeaserCity")]
    public partial class TeaserCity
    {
        public int TeaserCityId { get; set; }

        [StringLength(255)]
        public string City { get; set; }

        [StringLength(20)]
        public string State { get; set; }

        [StringLength(255)]
        public string Country { get; set; }

        public DateTime? ReleaseDate { get; set; }
    }
}
