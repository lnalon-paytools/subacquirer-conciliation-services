namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ApiKey")]
    public partial class ApiKey
    {
        [StringLength(8000)]
        public string Id { get; set; }

        [StringLength(8000)]
        public string UserAuthId { get; set; }

        [StringLength(8000)]
        public string Environment { get; set; }

        [StringLength(8000)]
        public string KeyType { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? CancelledDate { get; set; }

        [StringLength(8000)]
        public string Notes { get; set; }

        public int? RefId { get; set; }

        [StringLength(8000)]
        public string RefIdStr { get; set; }

        public string Meta { get; set; }
    }
}
