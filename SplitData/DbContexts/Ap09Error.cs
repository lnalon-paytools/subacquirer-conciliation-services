namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap09Error
    {
        public int Ap09ErrorId { get; set; }

        public int Ap09Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Ap09 Ap09 { get; set; }
    }
}
