namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsProducts
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantsProducts()
        {
            ClientMerchantsProductTaxes = new HashSet<ClientMerchantsProductTaxes>();
        }

        public int ClientMerchantsProductsId { get; set; }

        [StringLength(8000)]
        public string Brand { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsProductTaxes> ClientMerchantsProductTaxes { get; set; }
    }
}
