namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsTerminals
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantsTerminals()
        {
            ClientMerchantsTransaction = new HashSet<ClientMerchantsTransaction>();
        }

        public int ClientMerchantsTerminalsId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Type { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        public bool Active { get; set; }

        public int ClientMerchantsBranchId { get; set; }

        public virtual ClientMerchantsBranch ClientMerchantsBranch { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTransaction> ClientMerchantsTransaction { get; set; }
    }
}
