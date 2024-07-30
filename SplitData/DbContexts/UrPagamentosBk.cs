namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UrPagamentosBk")]
    public partial class UrPagamentosBk
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UrPagamentosId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(8000)]
        public string StatusUr { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(8000)]
        public string CodUr { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(8000)]
        public string CodUrCrip { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(8000)]
        public string DocEc { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(8000)]
        public string Arranjo { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime DtPrevisao { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(8000)]
        public string LayoutArquivo { get; set; }

        [Key]
        [Column(Order = 8)]
        public decimal Valor { get; set; }

        [Key]
        [Column(Order = 9)]
        public bool DisponivelParaBaixa { get; set; }

        [Key]
        [Column(Order = 10)]
        public bool ParaAtualizar { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime DtCriacao { get; set; }

        public DateTime? DtEnvio { get; set; }

        public DateTime? DtAtualizacao { get; set; }

        [StringLength(8000)]
        public string docSub { get; set; }

        public decimal? ValorLiquido { get; set; }

        public decimal? ValorAntecipado { get; set; }

        public decimal? ValorAdquirente { get; set; }

        [StringLength(8000)]
        public string TipoContaBancaria { get; set; }

        [StringLength(8000)]
        public string CodBanco { get; set; }

        [StringLength(8000)]
        public string Ispb { get; set; }

        [StringLength(8000)]
        public string Agencia { get; set; }

        [StringLength(8000)]
        public string NumeroConta { get; set; }

        [StringLength(8000)]
        public string DocContaBancaria { get; set; }

        [StringLength(8000)]
        public string MotivoNaoPagamento { get; set; }

        public bool? TemErro { get; set; }

        public int? UrPagamentoStatusId { get; set; }
    }
}
