namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantsPartners
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantsPartners()
        {
            ClientMerchantsHotDeals = new HashSet<ClientMerchantsHotDeals>();
        }

        [StringLength(8000)]
        public string Name { get; set; }

        [Key]
        public int ClientMerchanstPartnersId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsHotDeals> ClientMerchantsHotDeals { get; set; }
    }
}
