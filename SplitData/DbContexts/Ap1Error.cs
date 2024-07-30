namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap1Error
    {
        public int Ap1ErrorId { get; set; }

        public int Ap1Id { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorMessage { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Ap1 Ap1 { get; set; }
    }
}
