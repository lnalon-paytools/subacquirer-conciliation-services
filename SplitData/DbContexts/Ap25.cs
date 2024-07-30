namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap25
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap25()
        {
            Ap25Error = new HashSet<Ap25Error>();
        }

        public int Ap25Id { get; set; }

        [Required]
        [StringLength(255)]
        public string RefExterna { get; set; }

        public DateTime DataReferencia { get; set; }

        public int ClientMerchantStatusId { get; set; }

        [Required]
        [StringLength(255)]
        public string Icparticipante { get; set; }

        public int QtdUsuariosFinaisRecebedores { get; set; }

        [StringLength(255)]
        public string Protocolo { get; set; }

        public int ConciliationStatusId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual ClientMerchantStatuses ClientMerchantStatuses { get; set; }

        public virtual ConciliationStatus ConciliationStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap25Error> Ap25Error { get; set; }
    }
}
