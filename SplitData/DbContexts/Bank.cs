namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Bank")]
    public partial class Bank
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Bank()
        {
            AdiqFileItems = new HashSet<AdiqFileItems>();
            ClientMerchantReceiverBanckAccount = new HashSet<ClientMerchantReceiverBanckAccount>();
            ClientMerchantOnboardingBankAccounts = new HashSet<ClientMerchantOnboardingBankAccounts>();
            TradeRepresentativePayments = new HashSet<TradeRepresentativePayments>();
            BankAccount = new HashSet<BankAccount>();
            BankFiles = new HashSet<BankFiles>();
            BoletoMdr = new HashSet<BoletoMdr>();
            MerchantBankAccount = new HashSet<MerchantBankAccount>();
            MerchantPaymentOperation = new HashSet<MerchantPaymentOperation>();
            SaleBoleto = new HashSet<SaleBoleto>();
            TradeRepresentativeBankAccounts = new HashSet<TradeRepresentativeBankAccounts>();
        }

        [StringLength(10)]
        public string BankId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Ispbcode { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AdiqFileItems> AdiqFileItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantReceiverBanckAccount> ClientMerchantReceiverBanckAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardingBankAccounts> ClientMerchantOnboardingBankAccounts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BankAccount> BankAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BankFiles> BankFiles { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BoletoMdr> BoletoMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBankAccount> MerchantBankAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPaymentOperation> MerchantPaymentOperation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleBoleto> SaleBoleto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBankAccounts> TradeRepresentativeBankAccounts { get; set; }
    }
}
