namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class fraude_santander
    {
        public int id { get; set; }

        public DateTime? data { get; set; }

        public decimal? valor { get; set; }

        public string card { get; set; }
    }
}
