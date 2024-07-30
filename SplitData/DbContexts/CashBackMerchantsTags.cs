namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashBackMerchantsTags
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackMerchantsTags()
        {
            ClientMerchantsTags = new HashSet<ClientMerchantsTags>();
            CashBackMerchantsTags1 = new HashSet<CashBackMerchantsTags>();
        }

        public int CashBackMerchantsTagsId { get; set; }

        [StringLength(100)]
        public string Description { get; set; }

        public int? ParentId { get; set; }

        [StringLength(500)]
        public string Path { get; set; }

        public int? ParentLevel { get; set; }

        [StringLength(1000)]
        public string BreadCrumbDescription { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTags> ClientMerchantsTags { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackMerchantsTags> CashBackMerchantsTags1 { get; set; }

        public virtual CashBackMerchantsTags CashBackMerchantsTags2 { get; set; }
    }
}
