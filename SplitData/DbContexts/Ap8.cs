namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap8
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Ap8()
        {
            Ap8EfeitosContrato = new HashSet<Ap8EfeitosContrato>();
        }

        public int Ap8Id { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string DocSub { get; set; }

        [StringLength(8000)]
        public string ConstunidadeRecebivel { get; set; }

        [StringLength(8000)]
        public string UsuFinalRecebedor { get; set; }

        [StringLength(8000)]
        public string Arranjo { get; set; }

        public DateTime? DtLiquidacao { get; set; }

        [StringLength(8000)]
        public string DocTitularRecebivel { get; set; }

        public bool Active { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap8EfeitosContrato> Ap8EfeitosContrato { get; set; }
    }
}
