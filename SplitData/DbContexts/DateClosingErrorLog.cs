namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DateClosingErrorLog")]
    public partial class DateClosingErrorLog
    {
        public int DateClosingErrorLogId { get; set; }

        public bool? Status { get; set; }

        [StringLength(2000)]
        public string Messageria { get; set; }

        [StringLength(2000)]
        public string InnerMessage { get; set; }

        public DateTime? ProcessedDate { get; set; }
    }
}
