namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class cartao_fraude_elo_um
    {
        public int id { get; set; }

        public string authcode { get; set; }

        public string cardn { get; set; }
    }
}
