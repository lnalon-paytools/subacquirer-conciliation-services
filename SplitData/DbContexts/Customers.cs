namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Customers
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Customers()
        {
            CashBackAccount = new HashSet<CashBackAccount>();
            CashbackAnswer = new HashSet<CashbackAnswer>();
            CashBackDailyTransactionByCustomer = new HashSet<CashBackDailyTransactionByCustomer>();
            CashbackInviteLink = new HashSet<CashbackInviteLink>();
            CashbackInviteLinkCustomers = new HashSet<CashbackInviteLinkCustomers>();
            CashBackInvites = new HashSet<CashBackInvites>();
            CashbackProviderCustomers = new HashSet<CashbackProviderCustomers>();
            CashbackSurveySent = new HashSet<CashbackSurveySent>();
            CashbackVoucherCustomer = new HashSet<CashbackVoucherCustomer>();
            ClientMerchantsSellersBlacklist = new HashSet<ClientMerchantsSellersBlacklist>();
            ClientMerchantsSellersWhitelist = new HashSet<ClientMerchantsSellersWhitelist>();
            CustomerInvitationMethodRegister = new HashSet<CustomerInvitationMethodRegister>();
            CustomerPreferences = new HashSet<CustomerPreferences>();
            DashboardAccess = new HashSet<DashboardAccess>();
            MarketPlaceAccountTransaction = new HashSet<MarketPlaceAccountTransaction>();
            MerchantsRatings = new HashSet<MerchantsRatings>();
            PhoneRegister = new HashSet<PhoneRegister>();
        }

        [StringLength(100)]
        public string Email { get; set; }

        public bool? EmailConfirmed { get; set; }

        [StringLength(4000)]
        public string PasswordHash { get; set; }

        [StringLength(4000)]
        public string SecurityStamp { get; set; }

        [StringLength(4000)]
        public string PhoneNumber { get; set; }

        public bool? PhoneNumberConfirmed { get; set; }

        public bool? TwoFactorEnabled { get; set; }

        public DateTime? LockoutEndDateUtc { get; set; }

        public bool? LockoutEnabled { get; set; }

        public int? AccessFailedCount { get; set; }

        [Required]
        [StringLength(256)]
        public string UserName { get; set; }

        [Required]
        [StringLength(15)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        public byte[] ProfilePhoto { get; set; }

        [StringLength(8000)]
        public string Pin { get; set; }

        [Key]
        public string CustomerId { get; set; }

        public int? Facebook_Id { get; set; }

        public bool? Active { get; set; }

        [StringLength(50)]
        public string CurrentDevice { get; set; }

        public DateTime? CreateDate { get; set; }

        public int? UserGroupId { get; set; }

        [StringLength(256)]
        public string Platform { get; set; }

        [StringLength(8000)]
        public string NewPhoneNumber { get; set; }

        [StringLength(8000)]
        public string DashboardJson { get; set; }

        [StringLength(8000)]
        public string CurrentCity { get; set; }

        public bool? RequireReset { get; set; }

        public string ResetToken { get; set; }

        public string Secrect { get; set; }

        public string RefreshToken { get; set; }

        public string ResetedPass { get; set; }

        [StringLength(32)]
        public string FacebookNewId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccount> CashBackAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackDailyTransactionByCustomer> CashBackDailyTransactionByCustomer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackInviteLink> CashbackInviteLink { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackInviteLinkCustomers> CashbackInviteLinkCustomers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackInvites> CashBackInvites { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProviderCustomers> CashbackProviderCustomers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveySent> CashbackSurveySent { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackVoucherCustomer> CashbackVoucherCustomer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsSellersBlacklist> ClientMerchantsSellersBlacklist { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsSellersWhitelist> ClientMerchantsSellersWhitelist { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomerInvitationMethodRegister> CustomerInvitationMethodRegister { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomerPreferences> CustomerPreferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DashboardAccess> DashboardAccess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantsRatings> MerchantsRatings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PhoneRegister> PhoneRegister { get; set; }
    }
}
