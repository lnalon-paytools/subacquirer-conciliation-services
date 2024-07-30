namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleMetadata")]
    public partial class SaleMetadata
    {
        public int SaleMetadataId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Value { get; set; }

        [StringLength(8000)]
        public string CompanyId { get; set; }

        public int SaleId { get; set; }

        public virtual Sale Sale { get; set; }
    }
}
