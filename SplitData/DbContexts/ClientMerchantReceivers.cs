namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantReceivers
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantReceivers()
        {
            ClientMerchantReceiverBanckAccount = new HashSet<ClientMerchantReceiverBanckAccount>();
            ClientMerchantSplitReceivers = new HashSet<ClientMerchantSplitReceivers>();
        }

        [Key]
        public int ClientMerchantReceiverId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Email { get; set; }

        [StringLength(8000)]
        public string Phone { get; set; }

        [StringLength(8000)]
        public string CellPhone { get; set; }

        public bool? Active { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(8000)]
        public string Nickname { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantReceiverBanckAccount> ClientMerchantReceiverBanckAccount { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantSplitReceivers> ClientMerchantSplitReceivers { get; set; }
    }
}
