namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TesteQueue")]
    public partial class TesteQueue
    {
        public int Id { get; set; }

        public int? InstallmentId { get; set; }
    }
}
