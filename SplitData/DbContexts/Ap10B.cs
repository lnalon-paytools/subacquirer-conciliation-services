namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap10B
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap10B()
        {
            Ap10BError = new HashSet<Ap10BError>();
            Ap10BLiquidacao = new HashSet<Ap10BLiquidacao>();
        }

        public int Ap10BId { get; set; }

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

        [Required]
        [StringLength(255)]
        public string DocEc { get; set; }

        [StringLength(255)]
        public string Protocolo { get; set; }

        public int ConciliationStatusId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ConciliationStatus ConciliationStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap10BError> Ap10BError { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap10BLiquidacao> Ap10BLiquidacao { get; set; }
    }
}
