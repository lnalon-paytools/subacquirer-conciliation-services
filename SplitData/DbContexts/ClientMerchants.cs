namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchants
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchants()
        {
            AccountSaleMerchant = new HashSet<AccountSaleMerchant>();
            ActingStates = new HashSet<ActingStates>();
            AntecipationRequest = new HashSet<AntecipationRequest>();
            Ap1 = new HashSet<Ap1>();
            Ap8 = new HashSet<Ap8>();
            BoletoNegotiation = new HashSet<BoletoNegotiation>();
            CashBackAccountTransactionMerchant = new HashSet<CashBackAccountTransactionMerchant>();
            CashBackDailyTransactionByCustomer = new HashSet<CashBackDailyTransactionByCustomer>();
            CashbackVoucher = new HashSet<CashbackVoucher>();
            CercUrs = new HashSet<CercUrs>();
            ClientMerchantAddresses = new HashSet<ClientMerchantAddresses>();
            ClientMerchantAlias = new HashSet<ClientMerchantAlias>();
            ClientMerchantCancelHistory = new HashSet<ClientMerchantCancelHistory>();
            ClientMerchantGroups = new HashSet<ClientMerchantGroups>();
            CLientMerchantKycs1 = new HashSet<CLientMerchantKycs>();
            ClientMerchantLink = new HashSet<ClientMerchantLink>();
            ClientMerchantLoginHistories = new HashSet<ClientMerchantLoginHistories>();
            ClientMerchantLogs = new HashSet<ClientMerchantLogs>();
            ClientMerchantNote = new HashSet<ClientMerchantNote>();
            ClientMerchantOnboardings = new HashSet<ClientMerchantOnboardings>();
            ClientMerchantOnboardReport = new HashSet<ClientMerchantOnboardReport>();
            ClientMerchantPartner = new HashSet<ClientMerchantPartner>();
            ClientMerchantPercentageRates = new HashSet<ClientMerchantPercentageRates>();
            ClientMerchantPortalUsers = new HashSet<ClientMerchantPortalUsers>();
            ClientMerchantReceivers = new HashSet<ClientMerchantReceivers>();
            ClientMerchantSplitRules = new HashSet<ClientMerchantSplitRules>();
            ClientMerchantSignContracts = new HashSet<ClientMerchantSignContracts>();
            MerchantDocument = new HashSet<MerchantDocument>();
            RtmPayments = new HashSet<RtmPayments>();
            TradeRepresentativePayments = new HashSet<TradeRepresentativePayments>();
            TradeRepresentativeBalances = new HashSet<TradeRepresentativeBalances>();
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            ClientMerchantsAttributes = new HashSet<ClientMerchantsAttributes>();
            ClientMerchantsBranch = new HashSet<ClientMerchantsBranch>();
            ClientMerchantsCurrentAccount = new HashSet<ClientMerchantsCurrentAccount>();
            ClientMerchantsHotDeals = new HashSet<ClientMerchantsHotDeals>();
            ClientMerchantsProducts = new HashSet<ClientMerchantsProducts>();
            ClientMerchantsRatesMdr = new HashSet<ClientMerchantsRatesMdr>();
            ClientMerchantsRental = new HashSet<ClientMerchantsRental>();
            ClientMerchantsSellers = new HashSet<ClientMerchantsSellers>();
            ClientMerchantsTransaction = new HashSet<ClientMerchantsTransaction>();
            ClientMerchantsTransactions = new HashSet<ClientMerchantsTransactions>();
            ClientMerchantsUser = new HashSet<ClientMerchantsUser>();
            ClientMerchantWorkingHours = new HashSet<ClientMerchantWorkingHours>();
            ClientMerchantsActiveBlacklist = new HashSet<ClientMerchantsActiveBlacklist>();
            ClientMerchantsSellersBlacklist = new HashSet<ClientMerchantsSellersBlacklist>();
            ClientMerchantsSellersWhitelist = new HashSet<ClientMerchantsSellersWhitelist>();
            CustomerRequests = new HashSet<CustomerRequests>();
            CustomersMerchantsFavorites = new HashSet<CustomersMerchantsFavorites>();
            Installations = new HashSet<Installations>();
            MarketPlaceAccountTransaction = new HashSet<MarketPlaceAccountTransaction>();
            MarketPlaceAccountTransactionPaymentMerchant = new HashSet<MarketPlaceAccountTransactionPaymentMerchant>();
            MarketPlaceAccountTransactionPaymentTransactions = new HashSet<MarketPlaceAccountTransactionPaymentTransactions>();
            MarketPlaceBulkAnticipations = new HashSet<MarketPlaceBulkAnticipations>();
            MerchantAccount = new HashSet<MerchantAccount>();
            MerchantBalance = new HashSet<MerchantBalance>();
            MerchantBalanceFuture = new HashSet<MerchantBalanceFuture>();
            MerchantBankAccount = new HashSet<MerchantBankAccount>();
            MerchantCaptureMethod1 = new HashSet<MerchantCaptureMethod>();
            MerchantCaptureMethodAntecipation = new HashSet<MerchantCaptureMethodAntecipation>();
            MerchantExtraData = new HashSet<MerchantExtraData>();
            MerchantFile = new HashSet<MerchantFile>();
            MerchantPayment = new HashSet<MerchantPayment>();
            MerchantPaymentFrequency = new HashSet<MerchantPaymentFrequency>();
            MobileSimCardHistorical = new HashSet<MobileSimCardHistorical>();
            Rental = new HashSet<Rental>();
            RentalConfiguration = new HashSet<RentalConfiguration>();
            RentEstablishments = new HashSet<RentEstablishments>();
            Sale = new HashSet<Sale>();
            SaleBoleto = new HashSet<SaleBoleto>();
            SaleSplits = new HashSet<SaleSplits>();
            SaleSplits1 = new HashSet<SaleSplits>();
            TerminalHistorical = new HashSet<TerminalHistorical>();
            TradeRepresentativeClients = new HashSet<TradeRepresentativeClients>();
            ClientMerchantsFirstTransaction = new HashSet<ClientMerchantsFirstTransaction>();
            ClientMerchantsTags = new HashSet<ClientMerchantsTags>();
        }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string AddrLine1 { get; set; }

        [StringLength(8000)]
        public string AddrLine2 { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        [StringLength(8000)]
        public string PhoneNumber { get; set; }

        public byte[] Thumbnail { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public int? AvgRating { get; set; }

        [StringLength(8000)]
        public string Category { get; set; }

        public bool? IsActive { get; set; }

        [StringLength(8000)]
        public string WebSite { get; set; }

        [StringLength(8000)]
        public string AdmEmail { get; set; }

        public int? ClientId { get; set; }

        [StringLength(8000)]
        public string Subkey { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public int? EstablishmenTypeId { get; set; }

        [StringLength(8000)]
        public string State { get; set; }

        [StringLength(8000)]
        public string Country { get; set; }

        [StringLength(8000)]
        public string PostalCode { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        public bool? AutomaticWithdraw { get; set; }

        [StringLength(8000)]
        public string Password { get; set; }

        [StringLength(8000)]
        public string AccessCode { get; set; }

        [StringLength(256)]
        public string Email { get; set; }

        public bool? EmailConfirmed { get; set; }

        [StringLength(4000)]
        public string PasswordHash { get; set; }

        [StringLength(4000)]
        public string SecurityStamp { get; set; }

        [StringLength(4000)]
        public string PhoneNumber1 { get; set; }

        public bool? TwoFactorEnabled { get; set; }

        public bool? PhoneNumberConfirmed { get; set; }

        public DateTime? LockoutEndDateUtc { get; set; }

        public bool? LockoutEnabled { get; set; }

        public int? AccessFailedCount { get; set; }

        [StringLength(256)]
        public string UserName { get; set; }

        [Key]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public bool? ShowInApp { get; set; }

        public bool? AutomaticPayment { get; set; }

        public bool? AllowsAnticipation { get; set; }

        public bool? ActiveConversionCampaign { get; set; }

        public decimal? ConversionCampaignRevenue { get; set; }

        public bool? HotDeal { get; set; }

        public decimal? ConversionCampaignIndication { get; set; }

        public DateTime? RegisterDate { get; set; }

        public DateTime DateJoined { get; set; }

        [StringLength(8000)]
        public string LegalTaxName { get; set; }

        public bool? TypeCompany { get; set; }

        [StringLength(8000)]
        public string Neighborhood { get; set; }

        [StringLength(8000)]
        public string ZipCode { get; set; }

        [StringLength(8000)]
        public string Number { get; set; }

        [StringLength(8000)]
        public string SoftDescriptor { get; set; }

        public int? MccId { get; set; }

        [StringLength(100)]
        public string ContactName { get; set; }

        public int? PosQuantity { get; set; }

        public bool? AutomaticAntecipation { get; set; }

        [StringLength(8000)]
        public string OBS { get; set; }

        public bool? ShowAntecipation { get; set; }

        public bool? ShowTax { get; set; }

        public bool? ShowTerminalQtd { get; set; }

        [StringLength(8000)]
        public string DayOfPaymentCron { get; set; }

        public decimal? MinValueLiquidation { get; set; }

        [StringLength(512)]
        public string RefCode { get; set; }

        [StringLength(8000)]
        public string ContractNumber { get; set; }

        public string LiquidationType { get; set; }

        public bool? ShowExtract { get; set; }

        public string PortalAcceptedLocation { get; set; }

        public DateTime? PortalAcceptedDate { get; set; }

        [StringLength(50)]
        public string PortalAcceptedIp { get; set; }

        public byte[] PortalAcceptedSignature { get; set; }

        [StringLength(150)]
        public string PortalAcceptedName { get; set; }

        [StringLength(150)]
        public string PortalAcceptedTaxId { get; set; }

        public bool? PortalAccepted { get; set; }

        public string PortalAcceptedBrowser { get; set; }

        public bool? BlockTaxBankAccount { get; set; }

        public decimal? DefaultValueLiquidation { get; set; }

        public bool? ShowBoleto { get; set; }

        public bool? ShowLogistica { get; set; }

        public decimal? DefaultMinimumTariffAmount { get; set; }

        [StringLength(50)]
        public string IdWallConsult { get; set; }

        public bool? OnlyShowSale { get; set; }

        public bool? ShowPaymentLink { get; set; }

        public bool? SendedToCerc { get; set; }

        public bool? CercBankAccountBlocked { get; set; }

        public bool? DisableClearSale { get; set; }

        public DateTime? CercRegisteredAt { get; set; }

        public DateTime? CercUpdatedAt { get; set; }

        [StringLength(8000)]
        public string CercStatus { get; set; }

        public bool EcommerceGateway { get; set; }

        public bool Link { get; set; }

        public bool POS { get; set; }

        public bool TEF { get; set; }

        public bool? EventualAntecipation { get; set; }

        public decimal? RateAntecipation { get; set; }

        public bool? MadeFirstAccess { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public bool? ShowSimulator { get; set; }

        public DateTime? LastChangePassword { get; set; }

        public bool Partcipant { get; set; }

        public decimal? MerchantCaptureMethod { get; set; }

        public bool? ShowContract { get; set; }

        [Required]
        [StringLength(255)]
        public string CodigoCnae { get; set; }

        [Required]
        [StringLength(255)]
        public string RamoDeAtividade { get; set; }

        [Required]
        [StringLength(255)]
        public string PerfilRedeSocial { get; set; }

        public decimal FaturamentoMensal { get; set; }

        public decimal VolumeFaturamentoDosUltimosTresAnos { get; set; }

        public decimal TicketMedio { get; set; }

        public bool? ShowSaleSplit { get; set; }

        public int ClientMerchantStatusId { get; set; }

        public Guid? CLientMerchantKycId { get; set; }

        [StringLength(255)]
        public string TrackingCode { get; set; }

        public int TradeRepresentativeRateTypeId { get; set; }

        [StringLength(255)]
        public string MothersName { get; set; }

        public DateTime? BirthDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AccountSaleMerchant> AccountSaleMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActingStates> ActingStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AntecipationRequest> AntecipationRequest { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap1> Ap1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ap8> Ap8 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BoletoNegotiation> BoletoNegotiation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackAccountTransactionMerchant> CashBackAccountTransactionMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackDailyTransactionByCustomer> CashBackDailyTransactionByCustomer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackVoucher> CashbackVoucher { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercUrs> CercUrs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantAddresses> ClientMerchantAddresses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantAlias> ClientMerchantAlias { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantCancelHistory> ClientMerchantCancelHistory { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantGroups> ClientMerchantGroups { get; set; }

        public virtual CLientMerchantKycs CLientMerchantKycs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CLientMerchantKycs> CLientMerchantKycs1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantLink> ClientMerchantLink { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantLoginHistories> ClientMerchantLoginHistories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantLogs> ClientMerchantLogs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantNote> ClientMerchantNote { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantOnboardReport> ClientMerchantOnboardReport { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantPartner> ClientMerchantPartner { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantPercentageRates> ClientMerchantPercentageRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantPortalUsers> ClientMerchantPortalUsers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantReceivers> ClientMerchantReceivers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantSplitRules> ClientMerchantSplitRules { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantSignContracts> ClientMerchantSignContracts { get; set; }

        public virtual ClientMerchantStatuses ClientMerchantStatuses { get; set; }

        public virtual TradeRepresentativeRateTypes TradeRepresentativeRateTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantDocument> MerchantDocument { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPayments> RtmPayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalances> TradeRepresentativeBalances { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsAttributes> ClientMerchantsAttributes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsBranch> ClientMerchantsBranch { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsCurrentAccount> ClientMerchantsCurrentAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsHotDeals> ClientMerchantsHotDeals { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsProducts> ClientMerchantsProducts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsRatesMdr> ClientMerchantsRatesMdr { get; set; }

        public virtual ClientMerchantsRatingValues ClientMerchantsRatingValues { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsRental> ClientMerchantsRental { get; set; }

        public virtual ClientMerchantsSellerCommission ClientMerchantsSellerCommission { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsSellers> ClientMerchantsSellers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTransaction> ClientMerchantsTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTransactions> ClientMerchantsTransactions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsUser> ClientMerchantsUser { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantWorkingHours> ClientMerchantWorkingHours { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsActiveBlacklist> ClientMerchantsActiveBlacklist { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsSellersBlacklist> ClientMerchantsSellersBlacklist { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsSellersWhitelist> ClientMerchantsSellersWhitelist { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomerRequests> CustomerRequests { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CustomersMerchantsFavorites> CustomersMerchantsFavorites { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Installations> Installations { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentMerchant> MarketPlaceAccountTransactionPaymentMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccountTransactionPaymentTransactions> MarketPlaceAccountTransactionPaymentTransactions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceBulkAnticipations> MarketPlaceBulkAnticipations { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantAccount> MerchantAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalance> MerchantBalance { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceFuture> MerchantBalanceFuture { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBankAccount> MerchantBankAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCaptureMethod> MerchantCaptureMethod1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCaptureMethodAntecipation> MerchantCaptureMethodAntecipation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantExtraData> MerchantExtraData { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantFile> MerchantFile { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPayment> MerchantPayment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPaymentFrequency> MerchantPaymentFrequency { get; set; }

        public virtual Mcc Mcc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MobileSimCardHistorical> MobileSimCardHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Rental> Rental { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentalConfiguration> RentalConfiguration { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RentEstablishments> RentEstablishments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleBoleto> SaleBoleto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleSplits> SaleSplits1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TerminalHistorical> TerminalHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeClients> TradeRepresentativeClients { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsFirstTransaction> ClientMerchantsFirstTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsTags> ClientMerchantsTags { get; set; }
    }
}
