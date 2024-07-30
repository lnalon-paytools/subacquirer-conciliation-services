namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class fraude_cielo_22
    {
        public int id { get; set; }

        public string nsu { get; set; }

        public string codauth { get; set; }
    }
}
