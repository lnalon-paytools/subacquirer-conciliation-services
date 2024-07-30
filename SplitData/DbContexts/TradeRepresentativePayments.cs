namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativePayments
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativePayments()
        {
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            TradeRepresentativePaymentStatusHistories = new HashSet<TradeRepresentativePaymentStatusHistories>();
        }

        [Key]
        public int TradeRepresentativePaymentId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int TradeRepresentativePaymentStatusId { get; set; }

        public Guid TradeRepresentativeBankAccountId { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public decimal PaymentAmount { get; set; }

        public int QtdAccepted { get; set; }

        [Required]
        [StringLength(255)]
        public string Message { get; set; }

        [Required]
        [StringLength(255)]
        public string SendedBy { get; set; }

        public DateTime? ResponseDate { get; set; }

        public DateTime? SendDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime PrevisionPaymentDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeBankAccounts TradeRepresentativeBankAccounts { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        public virtual TradeRepresentativePaymentStatuses TradeRepresentativePaymentStatuses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentStatusHistories> TradeRepresentativePaymentStatusHistories { get; set; }
    }
}
