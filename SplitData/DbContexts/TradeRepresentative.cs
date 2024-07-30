namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentative")]
    public partial class TradeRepresentative
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentative()
        {
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
            Sale = new HashSet<Sale>();
            TradeRepresentativeTokens = new HashSet<TradeRepresentativeTokens>();
            TradeRepresentativeRates = new HashSet<TradeRepresentativeRates>();
            TradeRepresentativePayments = new HashSet<TradeRepresentativePayments>();
            TradeRepresentativeBalances = new HashSet<TradeRepresentativeBalances>();
            TradeRepresentativeAccounts = new HashSet<TradeRepresentativeAccounts>();
            TradeRepresentativeApiKey = new HashSet<TradeRepresentativeApiKey>();
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            TradeRepresentativeLogs = new HashSet<TradeRepresentativeLogs>();
            TradeRepresentativeLoginHistories = new HashSet<TradeRepresentativeLoginHistories>();
            TradeRepresentativeBankAccounts = new HashSet<TradeRepresentativeBankAccounts>();
            TradeRepresentativeClients = new HashSet<TradeRepresentativeClients>();
        }

        public int TradeRepresentativeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string Email { get; set; }

        [Required]
        [StringLength(8000)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(8000)]
        public string RG { get; set; }

        public bool Active { get; set; }

        public int Age { get; set; }

        [Required]
        [StringLength(8000)]
        public string Gender { get; set; }

        public DateTime BirthDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string ZipCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string Country { get; set; }

        [Required]
        [StringLength(8000)]
        public string State { get; set; }

        [Required]
        [StringLength(8000)]
        public string City { get; set; }

        [Required]
        [StringLength(8000)]
        public string Neighborhood { get; set; }

        [Required]
        [StringLength(8000)]
        public string Street { get; set; }

        [Required]
        [StringLength(8000)]
        public string Number { get; set; }

        [StringLength(8000)]
        public string Complement { get; set; }

        [Required]
        [StringLength(8000)]
        public string PhoneNumber { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        [StringLength(512)]
        public string Password { get; set; }

        [StringLength(512)]
        public string SaltPassword { get; set; }

        [StringLength(512)]
        public string AllowedColumns { get; set; }

        public bool? IsAdmin { get; set; }

        [StringLength(50)]
        public string CellPhone { get; set; }

        [StringLength(300)]
        public string Description { get; set; }

        public int FailedLoginCount { get; set; }

        public int? TradeRepresentativeTypeId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [Required]
        [StringLength(255)]
        public string DaysOfPayment { get; set; }

        public int? TradeRepresentativePlanId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeTokens> TradeRepresentativeTokens { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeRates> TradeRepresentativeRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalances> TradeRepresentativeBalances { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeAccounts> TradeRepresentativeAccounts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeApiKey> TradeRepresentativeApiKey { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        public virtual TradeRepresentativePlans TradeRepresentativePlans { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeLogs> TradeRepresentativeLogs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeLoginHistories> TradeRepresentativeLoginHistories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBankAccounts> TradeRepresentativeBankAccounts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeClients> TradeRepresentativeClients { get; set; }
    }
}
