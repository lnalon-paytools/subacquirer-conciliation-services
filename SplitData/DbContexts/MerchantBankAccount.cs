namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantBankAccount")]
    public partial class MerchantBankAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MerchantBankAccount()
        {
            ClientMerchantAlias = new HashSet<ClientMerchantAlias>();
            RtmPayments = new HashSet<RtmPayments>();
            MerchantPayment = new HashSet<MerchantPayment>();
            MerchantPaymentOperation = new HashSet<MerchantPaymentOperation>();
        }

        [Key]
        public Guid AccountID { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountVerificationCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string BankBranchCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string BranchVerificationCode { get; set; }

        public bool Operation { get; set; }

        public bool Default { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string LegalTaxName { get; set; }

        [StringLength(8000)]
        public string CreatedBy { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool? IsWallet { get; set; }

        public bool? IsCercAccount { get; set; }

        public virtual Bank Bank { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantAlias> ClientMerchantAlias { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPayments> RtmPayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPayment> MerchantPayment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPaymentOperation> MerchantPaymentOperation { get; set; }
    }
}
