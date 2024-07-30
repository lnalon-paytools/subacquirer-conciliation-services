namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AzureSQLMaintenanceLog")]
    public partial class AzureSQLMaintenanceLog
    {
        public long id { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? OperationTime { get; set; }

        [StringLength(4000)]
        public string command { get; set; }

        [StringLength(4000)]
        public string ExtraInfo { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? StartTime { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? EndTime { get; set; }

        [StringLength(1000)]
        public string StatusMessage { get; set; }
    }
}
