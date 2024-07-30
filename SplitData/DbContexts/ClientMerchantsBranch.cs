namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantsBranch")]
    public partial class ClientMerchantsBranch
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantsBranch()
        {
            ClientMerchantsTerminals = new HashSet<ClientMerchantsTerminals>();
        }

        [Required]
        [StringLength(8000)]
        public string Ec { get; set; }

        [Required]
        [StringLength(8000)]
        public string Code { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int ClientMerchantsBranchId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTerminals> ClientMerchantsTerminals { get; set; }
    }
}
