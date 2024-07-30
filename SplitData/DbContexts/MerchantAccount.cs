namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantAccount")]
    public partial class MerchantAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantAccount()
        {
            MerchantBalance = new HashSet<MerchantBalance>();
            MerchantBalanceBlocked = new HashSet<MerchantBalanceBlocked>();
            MerchantBalanceFuture = new HashSet<MerchantBalanceFuture>();
            MerchantBalanceItem = new HashSet<MerchantBalanceItem>();
            MerchantBalanceOperation = new HashSet<MerchantBalanceOperation>();
            MerchantPayment = new HashSet<MerchantPayment>();
        }

        public int MerchantAccountId { get; set; }

        public decimal? WaitingFunds { get; set; }

        public decimal? Available { get; set; }

        public decimal? Transferred { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalance> MerchantBalance { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceBlocked> MerchantBalanceBlocked { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceFuture> MerchantBalanceFuture { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceItem> MerchantBalanceItem { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceOperation> MerchantBalanceOperation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPayment> MerchantPayment { get; set; }
    }
}
