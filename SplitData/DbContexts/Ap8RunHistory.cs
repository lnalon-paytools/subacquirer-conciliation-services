namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap8RunHistory
    {
        public int Ap8RunHistoryId { get; set; }

        public DateTime RunDate { get; set; }

        public DateTime LastWorkinDate { get; set; }

        public int ReadLines { get; set; }

        public int ProcessLines { get; set; }

        [StringLength(8000)]
        public string RunFile { get; set; }
    }
}
