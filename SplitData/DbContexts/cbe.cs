namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("cbe")]
    public partial class cbe
    {
        public int id { get; set; }

        public string card { get; set; }

        [Column(TypeName = "date")]
        public DateTime? datae { get; set; }

        public string codauth { get; set; }
    }
}
