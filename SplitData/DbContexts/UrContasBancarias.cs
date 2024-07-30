namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UrContasBancarias
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UrContasBancarias()
        {
            Ap10BLiquidacao = new HashSet<Ap10BLiquidacao>();
        }

        public int UrContasBancariasId { get; set; }

        public int UrPagamentosId { get; set; }

        [Required]
        [StringLength(8000)]
        public string DocConta { get; set; }

        [Required]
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

        [Required]
        [StringLength(8000)]
        public string TipoConta { get; set; }

        public decimal Valor { get; set; }

        public bool? IsCercAccount { get; set; }

        public int? Ap8EfeitosContratoId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap10BLiquidacao> Ap10BLiquidacao { get; set; }

        public virtual Ap8EfeitosContrato Ap8EfeitosContrato { get; set; }

        public virtual UrPagamentos UrPagamentos { get; set; }
    }
}
