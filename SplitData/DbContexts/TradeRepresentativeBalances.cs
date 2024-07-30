namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeBalances
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeBalances()
        {
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
        }

        [Key]
        public int TradeRepresentativeBalanceId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int BalanceTypeId { get; set; }

        public decimal OldBalance { get; set; }

        public decimal NewBalance { get; set; }

        public decimal GrossReleaseAmount { get; set; }

        public decimal ReleaseFee { get; set; }

        public decimal NetReleaseAmount { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        public int QtdAccepted { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual BalanceTypes BalanceTypes { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
