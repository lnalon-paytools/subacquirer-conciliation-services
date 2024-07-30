namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MonitoramentoContatos
    {
        [Key]
        public int MonitoramentoContatoId { get; set; }

        [Required]
        [StringLength(255)]
        public string Contato { get; set; }

        public int TipoDeContato { get; set; }

        [Required]
        [StringLength(255)]
        public string Nome { get; set; }

        public DateTime DataDeCriacao { get; set; }

        public DateTime? DataDeInativacao { get; set; }
    }
}
