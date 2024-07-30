namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap25Error
    {
        public int Ap25ErrorId { get; set; }

        public int Ap25Id { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorMessage { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorCode { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Ap25 Ap25 { get; set; }
    }
}
