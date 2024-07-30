namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantAlias
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantAlias()
        {
            ClientMerchantAliasError = new HashSet<ClientMerchantAliasError>();
        }

        public int ClientMerchantAliasId { get; set; }

        public Guid MerchantAccountId { get; set; }

        [StringLength(70)]
        public string AliasAccountId { get; set; }

        [Required]
        [StringLength(70)]
        public string CorrelationId { get; set; }

        [StringLength(70)]
        public string AliasOnboardingId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(70)]
        public string AliasCustomerId { get; set; }

        [StringLength(15)]
        public string BankId { get; set; }

        [StringLength(15)]
        public string Branch { get; set; }

        [StringLength(25)]
        public string AccountNumber { get; set; }

        [StringLength(10)]
        public string AccountDigit { get; set; }

        public int StatusAccountAliasId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? TerminatedAt { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantAliasError> ClientMerchantAliasError { get; set; }

        public virtual MerchantBankAccount MerchantBankAccount { get; set; }

        public virtual ClientMerchantAliasStatus ClientMerchantAliasStatus { get; set; }
    }
}
