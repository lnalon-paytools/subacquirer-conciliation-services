namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingBankAccounts
    {
        [Key]
        public int ClientMerchantOnboardingBankAccountId { get; set; }

        public int ClientMerchantOnboardingBankAccountTypeId { get; set; }

        public int ClientMerchantOnboardingId { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        [Required]
        [StringLength(255)]
        public string LegalTaxName { get; set; }

        [Required]
        [StringLength(14)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(255)]
        public string Branch { get; set; }

        [Required]
        [StringLength(255)]
        public string BranchDigit { get; set; }

        [Required]
        [StringLength(255)]
        public string Account { get; set; }

        [Required]
        [StringLength(255)]
        public string AccountDigit { get; set; }

        public bool IsDefault { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual ClientMerchantOnboardingBankAccountTypes ClientMerchantOnboardingBankAccountTypes { get; set; }

        public virtual ClientMerchantOnboardings ClientMerchantOnboardings { get; set; }
    }
}
