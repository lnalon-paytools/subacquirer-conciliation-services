namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalance")]
    public partial class MerchantBalance
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantBalance()
        {
            MerchantBalanceItem = new HashSet<MerchantBalanceItem>();
        }

        public int MerchantBalanceId { get; set; }

        public int MerchantAccountId { get; set; }

        public decimal? BalanceAmount { get; set; }

        public decimal? BalanceOldAmount { get; set; }

        public decimal? Amount { get; set; }

        public decimal? Fee { get; set; }

        public DateTime CreatedDate { get; set; }

        public decimal? NetAmount { get; set; }

        public int QtdAccepted { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int MovementTypeId { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public int? BalanceFutureId { get; set; }

        public int? ShopId { get; set; }

        public bool? Paid { get; set; }

        public decimal? RealNetAmount { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        public virtual MovementType MovementType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceItem> MerchantBalanceItem { get; set; }
    }
}
