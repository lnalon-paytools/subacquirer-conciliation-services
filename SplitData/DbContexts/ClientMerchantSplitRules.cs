namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantSplitRules
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantSplitRules()
        {
            ClientMerchantSplitReceivers = new HashSet<ClientMerchantSplitReceivers>();
        }

        [Key]
        public int ClientMerchantSplitRuleId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public bool IsDefault { get; set; }

        public int MaxPercentage { get; set; }

        public decimal MaxAmount { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantSplitReceivers> ClientMerchantSplitReceivers { get; set; }
    }
}
