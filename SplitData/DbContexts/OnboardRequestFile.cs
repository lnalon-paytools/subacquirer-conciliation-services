namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardRequestFile")]
    public partial class OnboardRequestFile
    {
        public int OnboardRequestFileId { get; set; }

        public int OnboardRequestId { get; set; }

        public int OnboardProcessUserId { get; set; }

        public DateTime DateUploded { get; set; }

        [StringLength(8000)]
        public string FileName { get; set; }

        public byte[] FileContent { get; set; }

        [StringLength(8000)]
        public string MIMEType { get; set; }

        public virtual OnboardRequest OnboardRequest { get; set; }

        public virtual OnboardUser OnboardUser { get; set; }
    }
}
