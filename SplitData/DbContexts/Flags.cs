namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Flags
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Flags()
        {
            ClientMerchantsTransaction = new HashSet<ClientMerchantsTransaction>();
        }

        [Key]
        public int FlagId { get; set; }

        [Required]
        [StringLength(30)]
        public string Name { get; set; }

        public bool Active { get; set; }

        [StringLength(8000)]
        public string FlagCode { get; set; }

        [StringLength(8000)]
        public string Icon { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTransaction> ClientMerchantsTransaction { get; set; }
    }
}
