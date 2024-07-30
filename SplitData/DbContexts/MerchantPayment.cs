namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantPayment")]
    public partial class MerchantPayment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantPayment()
        {
            MerchantBalanceBlocked = new HashSet<MerchantBalanceBlocked>();
        }

        public int MerchantPaymentId { get; set; }

        public int PaymentStatusId { get; set; }

        [Required]
        [StringLength(8000)]
        public string OperationId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public decimal? Amount { get; set; }

        public DateTime Date { get; set; }

        public DateTime? EffectiveDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool Closed { get; set; }

        [Required]
        [StringLength(8000)]
        public string LotNumber { get; set; }

        public int MerchantAccountId { get; set; }

        public int PaymentPeriodId { get; set; }

        public Guid? AccountID { get; set; }

        public bool? Downloaded { get; set; }

        [StringLength(8000)]
        public string ReturnMessage { get; set; }

        public DateTime? SendDate { get; set; }

        [StringLength(8000)]
        public string SendBy { get; set; }

        public int? BankFileId { get; set; }

        [StringLength(8000)]
        public string IdOnBankFile { get; set; }

        public bool? WaitingReturn { get; set; }

        public int? MerchantPaymentTypeId { get; set; }

        public DateTime? BlockedAt { get; set; }

        [StringLength(255)]
        public string BlockedByUser { get; set; }

        public DateTime? UnlockedAt { get; set; }

        [StringLength(255)]
        public string UnlockedByUser { get; set; }

        public bool? IsBlocked { get; set; }

        public virtual BankFiles BankFiles { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantAccount MerchantAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceBlocked> MerchantBalanceBlocked { get; set; }

        public virtual MerchantBankAccount MerchantBankAccount { get; set; }

        public virtual MerchantPaymentType MerchantPaymentType { get; set; }

        public virtual MerchantPaymentPeriod MerchantPaymentPeriod { get; set; }

        public virtual MerchantPaymentStatus MerchantPaymentStatus { get; set; }
    }
}
