namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConciliationFile")]
    public partial class ConciliationFile
    {
        [Key]
        public int FileId { get; set; }

        [StringLength(128)]
        public string FileName { get; set; }

        public DateTime? DownloadDate { get; set; }

        public DateTime ConciliationDate { get; set; }

        [StringLength(64)]
        public string StoneCode { get; set; }

        public DateTime? ProcessedDate { get; set; }

        public DateTime? StartedProcessingDateTime { get; set; }
    }
}
