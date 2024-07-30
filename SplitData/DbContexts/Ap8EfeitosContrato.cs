namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap8EfeitosContrato
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap8EfeitosContrato()
        {
            RtmPayments = new HashSet<RtmPayments>();
            UrContasBancarias = new HashSet<UrContasBancarias>();
        }

        public int Ap8EfeitosContratoId { get; set; }

        public int Ap8Id { get; set; }

        [StringLength(8000)]
        public string Protocolo { get; set; }

        [StringLength(8000)]
        public string IndicadorEfeitoContrato { get; set; }

        [StringLength(8000)]
        public string DocEntidadeRegistradora { get; set; }

        [StringLength(8000)]
        public string TipoEfeito { get; set; }

        [StringLength(8000)]
        public string DocBeneficiario { get; set; }

        [StringLength(8000)]
        public string RegrasDivisao { get; set; }

        public decimal? ValorComprometido { get; set; }

        [StringLength(8000)]
        public string NrDocTitularDomicilio { get; set; }

        [StringLength(8000)]
        public string TipoConta { get; set; }

        [StringLength(8000)]
        public string ISPB { get; set; }

        [Required]
        [StringLength(8000)]
        public string CodBanco { get; set; }

        [Required]
        [StringLength(8000)]
        public string Agencia { get; set; }

        [Required]
        [StringLength(8000)]
        public string DigAgencia { get; set; }

        [Required]
        [StringLength(8000)]
        public string Conta { get; set; }

        [Required]
        [StringLength(8000)]
        public string DigConta { get; set; }

        [StringLength(8000)]
        public string FileName { get; set; }

        public DateTime? ProcessDate { get; set; }

        public decimal? ValorPago { get; set; }

        public virtual Ap8 Ap8 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPayments> RtmPayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrContasBancarias> UrContasBancarias { get; set; }
    }
}
