namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBalanceOperation")]
    public partial class MerchantBalanceOperation
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantBalanceOperation()
        {
            MerchantBalanceOperation1 = new HashSet<MerchantBalanceOperation>();
            MerchantBalanceOperationSale = new HashSet<MerchantBalanceOperationSale>();
        }

        [Key]
        public int BalanceOperationId { get; set; }

        public decimal BalanceAmount { get; set; }

        public decimal BalanceOldAmount { get; set; }

        public decimal Amount { get; set; }

        public decimal Fee { get; set; }

        public DateTime CreatedDate { get; set; }

        public int MerchantAccountId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal AnticipationFee { get; set; }

        public decimal NetAmount { get; set; }

        public int QtdAccepted { get; set; }

        public DateTime? PaymentDate { get; set; }

        [StringLength(8000)]
        public string LotNumber { get; set; }

        public decimal Spread { get; set; }

        public DateTime ExpireDate { get; set; }

        public int? MovementTypeId { get; set; }

        public int? PaymentBalanceOperationId { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        public virtual MovementType MovementType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceOperation> MerchantBalanceOperation1 { get; set; }

        public virtual MerchantBalanceOperation MerchantBalanceOperation2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceOperationSale> MerchantBalanceOperationSale { get; set; }
    }
}
