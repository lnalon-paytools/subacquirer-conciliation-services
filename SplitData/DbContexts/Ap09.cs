namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap09
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap09()
        {
            Ap09Error = new HashSet<Ap09Error>();
        }

        public int Ap09Id { get; set; }

        [Required]
        [StringLength(255)]
        public string RefExterna { get; set; }

        public DateTime DataReferencia { get; set; }

        [Required]
        [StringLength(255)]
        public string ICParticipante { get; set; }

        [Required]
        [StringLength(255)]
        public string UsuarioFinalRecebedor { get; set; }

        [Required]
        [StringLength(3)]
        public string Arranjo { get; set; }

        public DateTime DataLiquidacao { get; set; }

        [Required]
        [StringLength(255)]
        public string Titular { get; set; }

        public decimal ValorBrutoTotal { get; set; }

        public decimal ValorConstituidoTotal { get; set; }

        public decimal ValorConstituidoPreContratado { get; set; }

        public decimal ValorLiquidadoPosContratada { get; set; }

        public decimal ValorTotalEfeitosDeContrato { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap09Error> Ap09Error { get; set; }
    }
}
