namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class fraude_master
    {
        public int id { get; set; }

        public string carnumber { get; set; }

        public string authcode { get; set; }
    }
}
