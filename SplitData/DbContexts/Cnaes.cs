namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Cnaes
    {
        [Key]
        public Guid CnaeId { get; set; }

        [Required]
        [StringLength(50)]
        public string DivisionCode { get; set; }

        [Required]
        [StringLength(1000)]
        public string Section { get; set; }

        [Required]
        [StringLength(1000)]
        public string Group { get; set; }

        [Required]
        [StringLength(30)]
        public string CnaeCode { get; set; }

        [Required]
        [StringLength(1000)]
        public string Denomination { get; set; }

        [Required]
        [StringLength(30)]
        public string MccCode { get; set; }

        public int? MccId { get; set; }

        public virtual Mcc Mcc { get; set; }
    }
}
