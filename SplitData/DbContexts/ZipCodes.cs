namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ZipCodes
    {
        [Key]
        [StringLength(5)]
        public string ZipCode { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(2)]
        public string ST { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DbGeography Geog { get; set; }
    }
}
