namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class a_historico_pos
    {
        [Column("Estabelecimento Comercial")]
        [StringLength(255)]
        public string Estabelecimento_Comercial { get; set; }

        [Column("Dt# da Transação")]
        public DateTime? Dt__da_Transação { get; set; }

        [Column("N POS")]
        public double? N_POS { get; set; }

        [StringLength(255)]
        public string F4 { get; set; }

        [Column("Cod estabelecimento")]
        public double Cod_estabelecimento { get; set; }

        [Column("Data Fim")]
        [StringLength(255)]
        public string Data_Fim { get; set; }

        [StringLength(255)]
        public string F7 { get; set; }

        [StringLength(255)]
        public string F8 { get; set; }

        public DateTime? F9 { get; set; }

        [StringLength(255)]
        public string F10 { get; set; }

        [StringLength(255)]
        public string F11 { get; set; }

        public double? F12 { get; set; }

        public int id { get; set; }
    }
}
