namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap10
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap10()
        {
            Ap10Error = new HashSet<Ap10Error>();
        }

        public int Ap10Id { get; set; }

        [Required]
        [StringLength(255)]
        public string RefExterna { get; set; }

        [Required]
        [StringLength(255)]
        public string Arranjo { get; set; }

        public DateTime DataReferencia { get; set; }

        [Required]
        [StringLength(255)]
        public string Icparticipante { get; set; }

        [StringLength(255)]
        public string Protocolo { get; set; }

        public decimal ValorBrutoTotal { get; set; }

        public decimal ValorConstituidoTotal { get; set; }

        public decimal ValorConstituidoPreContratado { get; set; }

        public decimal ValorLiquidadoPosContratada { get; set; }

        public decimal ValorTotalDosEfeitosDeContrato { get; set; }

        public int ConciliationStatusId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual ConciliationStatus ConciliationStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap10Error> Ap10Error { get; set; }
    }
}
