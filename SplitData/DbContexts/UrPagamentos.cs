namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UrPagamentos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UrPagamentos()
        {
            UrContasBancarias = new HashSet<UrContasBancarias>();
            UrPagamentoChargeback = new HashSet<UrPagamentoChargeback>();
            UrPagamentoErro = new HashSet<UrPagamentoErro>();
            UrParcelas = new HashSet<UrParcelas>();
        }

        public int UrPagamentosId { get; set; }

        [Required]
        [StringLength(8000)]
        public string StatusUr { get; set; }

        [Required]
        [StringLength(8000)]
        public string CodUr { get; set; }

        [Required]
        [StringLength(8000)]
        public string CodUrCrip { get; set; }

        [Required]
        [StringLength(8000)]
        public string DocEc { get; set; }

        [Required]
        [StringLength(8000)]
        public string Arranjo { get; set; }

        public DateTime DtPrevisao { get; set; }

        [Required]
        [StringLength(8000)]
        public string LayoutArquivo { get; set; }

        public decimal Valor { get; set; }

        public bool DisponivelParaBaixa { get; set; }

        public bool ParaAtualizar { get; set; }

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

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrContasBancarias> UrContasBancarias { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrPagamentoChargeback> UrPagamentoChargeback { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrPagamentoErro> UrPagamentoErro { get; set; }

        public virtual UrPagamentoStatus UrPagamentoStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrParcelas> UrParcelas { get; set; }
    }
}
