namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroup")]
    public partial class TradeRepresentativeGroup
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeGroup()
        {
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
            Sale = new HashSet<Sale>();
            TradeRepresentative = new HashSet<TradeRepresentative>();
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativeBalances = new HashSet<TradeRepresentativeBalances>();
            TradeRepresentativeTokens = new HashSet<TradeRepresentativeTokens>();
            TradeRepresentativePayments = new HashSet<TradeRepresentativePayments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            TradeRepresentativeLogs = new HashSet<TradeRepresentativeLogs>();
            TradeRepresentativeLoginHistories = new HashSet<TradeRepresentativeLoginHistories>();
            TradeRepresentativeGroupAccount = new HashSet<TradeRepresentativeGroupAccount>();
            TradeRepresentativeGroupBalance = new HashSet<TradeRepresentativeGroupBalance>();
            TradeRepresentativeGroupCallUrls = new HashSet<TradeRepresentativeGroupCallUrls>();
            TradeRepresentativeGroupMdr = new HashSet<TradeRepresentativeGroupMdr>();
            TradeRepresentativeGroupMdrHistorical = new HashSet<TradeRepresentativeGroupMdrHistorical>();
            TradeRepresentativeGroupPortal = new HashSet<TradeRepresentativeGroupPortal>();
            TradeRepresentativeInvoices = new HashSet<TradeRepresentativeInvoices>();
            TradeRepresentativeNotifications = new HashSet<TradeRepresentativeNotifications>();
        }

        public int TradeRepresentativeGroupId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public int? ID_Usuario { get; set; }

        public bool HasMdr { get; set; }

        public bool ComissionActive { get; set; }

        public bool LiquidationActive { get; set; }

        [StringLength(8000)]
        public string LegalName { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        public bool PayOnSale { get; set; }

        [StringLength(8000)]
        public string PaymentWalletId { get; set; }

        [StringLength(8000)]
        public string LogoUri { get; set; }

        public bool HasWalletAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentative> TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalances> TradeRepresentativeBalances { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeTokens> TradeRepresentativeTokens { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeLogs> TradeRepresentativeLogs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeLoginHistories> TradeRepresentativeLoginHistories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupAccount> TradeRepresentativeGroupAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupBalance> TradeRepresentativeGroupBalance { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupCallUrls> TradeRepresentativeGroupCallUrls { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupMdr> TradeRepresentativeGroupMdr { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupMdrHistorical> TradeRepresentativeGroupMdrHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeGroupPortal> TradeRepresentativeGroupPortal { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeInvoices> TradeRepresentativeInvoices { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeNotifications> TradeRepresentativeNotifications { get; set; }
    }
}
