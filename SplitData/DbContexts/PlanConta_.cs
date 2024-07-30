namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PlanConta$")]
    public partial class PlanConta_
    {
        [StringLength(255)]
        public string ID { get; set; }

        [StringLength(255)]
        public string Banco { get; set; }

        [Column("Nº banco")]
        [StringLength(255)]
        public string Nº_banco { get; set; }

        [Column("Ag#")]
        [StringLength(255)]
        public string Ag_ { get; set; }

        [StringLength(255)]
        public string F5 { get; set; }

        [StringLength(255)]
        public string OP { get; set; }

        [Column("Conta corrente")]
        [StringLength(255)]
        public string Conta_corrente { get; set; }

        [Column("dig#")]
        [StringLength(255)]
        public string dig_ { get; set; }

        [Column("conta poupança ")]
        [StringLength(255)]
        public string conta_poupança_ { get; set; }

        [Column("Dig#1")]
        [StringLength(255)]
        public string Dig_1 { get; set; }

        [Key]
        public int IdVe { get; set; }
    }
}
