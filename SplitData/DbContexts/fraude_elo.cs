namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class fraude_elo
    {
        public int id { get; set; }

        public string cd_auth { get; set; }

        public string numcard { get; set; }
    }
}
