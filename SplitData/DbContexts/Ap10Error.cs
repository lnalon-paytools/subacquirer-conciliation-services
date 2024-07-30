namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap10Error
    {
        public int Ap10ErrorId { get; set; }

        public int Ap10Id { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorMessage { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorCode { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Ap10 Ap10 { get; set; }
    }
}
