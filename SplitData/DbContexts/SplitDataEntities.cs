using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace SplitData.DbContexts
{
    public partial class SplitDataEntities : DbContext
    {
        public SplitDataEntities()
            : base("Data Source=bcpag-br-so.database.windows.net;Initial Catalog=backoffice_2024-08-07T11-00Z;user=bcpag;password=#KFnOLTU3dZw;") { }

        public virtual DbSet<a_historico_pos> a_historico_pos { get; set; }
        public virtual DbSet<AccountSaleMerchant> AccountSaleMerchant { get; set; }
        public virtual DbSet<Acquirer> Acquirer { get; set; }
        public virtual DbSet<AcquirerCode> AcquirerCode { get; set; }
        public virtual DbSet<AcquirerCodeMcc> AcquirerCodeMcc { get; set; }
        public virtual DbSet<AcquirerCodeTaxes> AcquirerCodeTaxes { get; set; }
        public virtual DbSet<AcquirerHostResponse> AcquirerHostResponse { get; set; }
        public virtual DbSet<AcquirerMerchantCode> AcquirerMerchantCode { get; set; }
        public virtual DbSet<ActingStates> ActingStates { get; set; }
        public virtual DbSet<AdiqFileItems> AdiqFileItems { get; set; }
        public virtual DbSet<AdiqFiles> AdiqFiles { get; set; }
        public virtual DbSet<AntecipationRequest> AntecipationRequest { get; set; }
        public virtual DbSet<AntecipationRequestStatus> AntecipationRequestStatus { get; set; }
        public virtual DbSet<Ap09> Ap09 { get; set; }
        public virtual DbSet<Ap09Error> Ap09Error { get; set; }
        public virtual DbSet<Ap1> Ap1 { get; set; }
        public virtual DbSet<Ap10> Ap10 { get; set; }
        public virtual DbSet<Ap10B> Ap10B { get; set; }
        public virtual DbSet<Ap10BError> Ap10BError { get; set; }
        public virtual DbSet<Ap10BLiquidacao> Ap10BLiquidacao { get; set; }
        public virtual DbSet<Ap10Error> Ap10Error { get; set; }
        public virtual DbSet<Ap1Error> Ap1Error { get; set; }
        public virtual DbSet<Ap1Status> Ap1Status { get; set; }
        public virtual DbSet<Ap25> Ap25 { get; set; }
        public virtual DbSet<Ap25Error> Ap25Error { get; set; }
        public virtual DbSet<Ap8> Ap8 { get; set; }
        public virtual DbSet<Ap8EfeitosContrato> Ap8EfeitosContrato { get; set; }
        public virtual DbSet<Ap8RunHistory> Ap8RunHistory { get; set; }
        public virtual DbSet<ApiKey> ApiKey { get; set; }
        public virtual DbSet<Apps> Apps { get; set; }
        public virtual DbSet<AppsCaptureType> AppsCaptureType { get; set; }
        public virtual DbSet<Asl> Asl { get; set; }
        public virtual DbSet<AzureSQLMaintenanceCMDQueue> AzureSQLMaintenanceCMDQueue { get; set; }
        public virtual DbSet<AzureSQLMaintenanceLog> AzureSQLMaintenanceLog { get; set; }
        public virtual DbSet<BalanceTypes> BalanceTypes { get; set; }
        public virtual DbSet<Bank> Bank { get; set; }
        public virtual DbSet<BankAccount> BankAccount { get; set; }
        public virtual DbSet<BankFileConfiguration> BankFileConfiguration { get; set; }
        public virtual DbSet<BankFiles> BankFiles { get; set; }
        public virtual DbSet<Bins> Bins { get; set; }
        public virtual DbSet<boleto_certo_> boleto_certo_ { get; set; }
        public virtual DbSet<BoletoMdr> BoletoMdr { get; set; }
        public virtual DbSet<BoletoNegotiation> BoletoNegotiation { get; set; }
        public virtual DbSet<Brand> Brand { get; set; }
        public virtual DbSet<BS2Token> BS2Token { get; set; }
        public virtual DbSet<CacheEntry> CacheEntry { get; set; }
        public virtual DbSet<CalendarHolidays> CalendarHolidays { get; set; }
        public virtual DbSet<CaptureMethodTerminals> CaptureMethodTerminals { get; set; }
        public virtual DbSet<CaptureMethodTerminals_bkp> CaptureMethodTerminals_bkp { get; set; }
        public virtual DbSet<CashBackAccount> CashBackAccount { get; set; }
        public virtual DbSet<CashBackAccountTransaction> CashBackAccountTransaction { get; set; }
        public virtual DbSet<CashBackAccountTransactionData> CashBackAccountTransactionData { get; set; }
        public virtual DbSet<CashBackAccountTransactionDataUnregistered> CashBackAccountTransactionDataUnregistered { get; set; }
        public virtual DbSet<CashBackAccountTransactionMerchant> CashBackAccountTransactionMerchant { get; set; }
        public virtual DbSet<CashBackAccountTransactionParcel> CashBackAccountTransactionParcel { get; set; }
        public virtual DbSet<CashBackAccountTransactionParcelUnregistered> CashBackAccountTransactionParcelUnregistered { get; set; }
        public virtual DbSet<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }
        public virtual DbSet<CashbackAccountTransactionRating> CashbackAccountTransactionRating { get; set; }
        public virtual DbSet<CashbackAccountTransactionRatingTags> CashbackAccountTransactionRatingTags { get; set; }
        public virtual DbSet<CashBackAccountTransactionUnregistered> CashBackAccountTransactionUnregistered { get; set; }
        public virtual DbSet<CashBackAccountTransferer> CashBackAccountTransferer { get; set; }
        public virtual DbSet<CashbackAnswer> CashbackAnswer { get; set; }
        public virtual DbSet<CashBackDailyTransactionByCustomer> CashBackDailyTransactionByCustomer { get; set; }
        public virtual DbSet<CashBackInviteFriends> CashBackInviteFriends { get; set; }
        public virtual DbSet<CashbackInviteLink> CashbackInviteLink { get; set; }
        public virtual DbSet<CashbackInviteLinkCustomers> CashbackInviteLinkCustomers { get; set; }
        public virtual DbSet<CashbackInviteRedeem> CashbackInviteRedeem { get; set; }
        public virtual DbSet<CashBackInvites> CashBackInvites { get; set; }
        public virtual DbSet<CashBackMerchantsTags> CashBackMerchantsTags { get; set; }
        public virtual DbSet<CashbackPlan> CashbackPlan { get; set; }
        public virtual DbSet<CashbackPlanCustomer> CashbackPlanCustomer { get; set; }
        public virtual DbSet<CashbackPlanInvitation> CashbackPlanInvitation { get; set; }
        public virtual DbSet<CashbackProductMerchant> CashbackProductMerchant { get; set; }
        public virtual DbSet<CashbackProvider> CashbackProvider { get; set; }
        public virtual DbSet<CashbackProviderCustomers> CashbackProviderCustomers { get; set; }
        public virtual DbSet<CashbackQuestion> CashbackQuestion { get; set; }
        public virtual DbSet<CashbackSurvey> CashbackSurvey { get; set; }
        public virtual DbSet<CashbackSurveyQuestion> CashbackSurveyQuestion { get; set; }
        public virtual DbSet<CashbackSurveySent> CashbackSurveySent { get; set; }
        public virtual DbSet<CashBackTransactionType> CashBackTransactionType { get; set; }
        public virtual DbSet<CashbackVoucher> CashbackVoucher { get; set; }
        public virtual DbSet<CashbackVoucherCustomer> CashbackVoucherCustomer { get; set; }
        public virtual DbSet<CercAppliedEffects> CercAppliedEffects { get; set; }
        public virtual DbSet<CercContractEffects> CercContractEffects { get; set; }
        public virtual DbSet<CercFiles> CercFiles { get; set; }
        public virtual DbSet<CercFilesError> CercFilesError { get; set; }
        public virtual DbSet<CercFileStatus> CercFileStatus { get; set; }
        public virtual DbSet<CercUrAccounts> CercUrAccounts { get; set; }
        public virtual DbSet<CercUrInstallments> CercUrInstallments { get; set; }
        public virtual DbSet<CercUrs> CercUrs { get; set; }
        public virtual DbSet<ClickSignDocuments> ClickSignDocuments { get; set; }
        public virtual DbSet<ClickSignDocumentStatuses> ClickSignDocumentStatuses { get; set; }
        public virtual DbSet<ClickSignDocumentStatusHistories> ClickSignDocumentStatusHistories { get; set; }
        public virtual DbSet<Client> Client { get; set; }
        public virtual DbSet<ClientMerchantAddresses> ClientMerchantAddresses { get; set; }
        public virtual DbSet<ClientMerchantAlias> ClientMerchantAlias { get; set; }
        public virtual DbSet<ClientMerchantAliasError> ClientMerchantAliasError { get; set; }
        public virtual DbSet<ClientMerchantAliasStatus> ClientMerchantAliasStatus { get; set; }
        public virtual DbSet<ClientMerchantCancelHistory> ClientMerchantCancelHistory { get; set; }
        public virtual DbSet<ClientMerchantGroups> ClientMerchantGroups { get; set; }
        public virtual DbSet<ClientMerchantGroupUsers> ClientMerchantGroupUsers { get; set; }
        public virtual DbSet<CLientMerchantKycs> CLientMerchantKycs { get; set; }
        public virtual DbSet<ClientMerchantLink> ClientMerchantLink { get; set; }
        public virtual DbSet<ClientMerchantLoginHistories> ClientMerchantLoginHistories { get; set; }
        public virtual DbSet<ClientMerchantLogs> ClientMerchantLogs { get; set; }
        public virtual DbSet<ClientMerchantNote> ClientMerchantNote { get; set; }
        public virtual DbSet<ClientMerchantOnboardingAddresses> ClientMerchantOnboardingAddresses { get; set; }
        public virtual DbSet<ClientMerchantOnboardingAdms> ClientMerchantOnboardingAdms { get; set; }
        public virtual DbSet<ClientMerchantOnboardingBankAccounts> ClientMerchantOnboardingBankAccounts { get; set; }
        public virtual DbSet<ClientMerchantOnboardingBankAccountTypes> ClientMerchantOnboardingBankAccountTypes { get; set; }
        public virtual DbSet<ClientMerchantOnboardingBaseRates> ClientMerchantOnboardingBaseRates { get; set; }
        public virtual DbSet<ClientMerchantOnboardingCaptureMethodRates> ClientMerchantOnboardingCaptureMethodRates { get; set; }
        public virtual DbSet<ClientMerchantOnboardingCaptureMethods> ClientMerchantOnboardingCaptureMethods { get; set; }
        public virtual DbSet<ClientMerchantOnboardingDocuments> ClientMerchantOnboardingDocuments { get; set; }
        public virtual DbSet<ClientMerchantOnboardingDocumentStatuses> ClientMerchantOnboardingDocumentStatuses { get; set; }
        public virtual DbSet<ClientMerchantOnboardingDocumentTypes> ClientMerchantOnboardingDocumentTypes { get; set; }
        public virtual DbSet<ClientMerchantOnboardingHistories> ClientMerchantOnboardingHistories { get; set; }
        public virtual DbSet<CLientMerchantOnboardingKycs> CLientMerchantOnboardingKycs { get; set; }
        public virtual DbSet<ClientMerchantOnboardingPendindSteps> ClientMerchantOnboardingPendindSteps { get; set; }
        public virtual DbSet<ClientMerchantOnboardingPhones> ClientMerchantOnboardingPhones { get; set; }
        public virtual DbSet<ClientMerchantOnboardings> ClientMerchantOnboardings { get; set; }
        public virtual DbSet<ClientMerchantOnboardingStepHistories> ClientMerchantOnboardingStepHistories { get; set; }
        public virtual DbSet<ClientMerchantOnboardingSteps> ClientMerchantOnboardingSteps { get; set; }
        public virtual DbSet<ClientMerchantOnboardReport> ClientMerchantOnboardReport { get; set; }
        public virtual DbSet<ClientMerchantPartner> ClientMerchantPartner { get; set; }
        public virtual DbSet<ClientMerchantPercentageRates> ClientMerchantPercentageRates { get; set; }
        public virtual DbSet<ClientMerchantPortalUsers> ClientMerchantPortalUsers { get; set; }
        public virtual DbSet<ClientMerchantReceiverBanckAccount> ClientMerchantReceiverBanckAccount { get; set; }
        public virtual DbSet<ClientMerchantReceivers> ClientMerchantReceivers { get; set; }
        public virtual DbSet<ClientMerchants> ClientMerchants { get; set; }
        public virtual DbSet<ClientMerchantsActiveBlacklist> ClientMerchantsActiveBlacklist { get; set; }
        public virtual DbSet<ClientMerchantsAttributes> ClientMerchantsAttributes { get; set; }
        public virtual DbSet<ClientMerchantsBranch> ClientMerchantsBranch { get; set; }
        public virtual DbSet<ClientMerchantsCashBack> ClientMerchantsCashBack { get; set; }
        public virtual DbSet<ClientMerchantsCurrentAccount> ClientMerchantsCurrentAccount { get; set; }
        public virtual DbSet<ClientMerchantsFirstTransaction> ClientMerchantsFirstTransaction { get; set; }
        public virtual DbSet<ClientMerchantsHotDeals> ClientMerchantsHotDeals { get; set; }
        public virtual DbSet<ClientMerchantSignContracts> ClientMerchantSignContracts { get; set; }
        public virtual DbSet<ClientMerchantsPartners> ClientMerchantsPartners { get; set; }
        public virtual DbSet<ClientMerchantSplitReceivers> ClientMerchantSplitReceivers { get; set; }
        public virtual DbSet<ClientMerchantSplitRules> ClientMerchantSplitRules { get; set; }
        public virtual DbSet<ClientMerchantsProducts> ClientMerchantsProducts { get; set; }
        public virtual DbSet<ClientMerchantsProductTaxes> ClientMerchantsProductTaxes { get; set; }
        public virtual DbSet<ClientMerchantsRatesMdr> ClientMerchantsRatesMdr { get; set; }
        public virtual DbSet<ClientMerchantsRatingValues> ClientMerchantsRatingValues { get; set; }
        public virtual DbSet<ClientMerchantsRental> ClientMerchantsRental { get; set; }
        public virtual DbSet<ClientMerchantsSellerCommission> ClientMerchantsSellerCommission { get; set; }
        public virtual DbSet<ClientMerchantsSellers> ClientMerchantsSellers { get; set; }
        public virtual DbSet<ClientMerchantsSellersBlacklist> ClientMerchantsSellersBlacklist { get; set; }
        public virtual DbSet<ClientMerchantsSellersWhitelist> ClientMerchantsSellersWhitelist { get; set; }
        public virtual DbSet<ClientMerchantsTags> ClientMerchantsTags { get; set; }
        public virtual DbSet<ClientMerchantStatuses> ClientMerchantStatuses { get; set; }
        public virtual DbSet<ClientMerchantsTerminals> ClientMerchantsTerminals { get; set; }
        public virtual DbSet<ClientMerchantsTransaction> ClientMerchantsTransaction { get; set; }
        public virtual DbSet<ClientMerchantsTransactions> ClientMerchantsTransactions { get; set; }
        public virtual DbSet<ClientMerchantsUser> ClientMerchantsUser { get; set; }
        public virtual DbSet<ClientMerchantWorkingHours> ClientMerchantWorkingHours { get; set; }
        public virtual DbSet<clisp> clisp { get; set; }
        public virtual DbSet<CloudWalkCalback> CloudWalkCalback { get; set; }
        public virtual DbSet<CloVisa> CloVisa { get; set; }
        public virtual DbSet<Cnaes> Cnaes { get; set; }
        public virtual DbSet<ConciliationFile> ConciliationFile { get; set; }
        public virtual DbSet<ConciliationLog> ConciliationLog { get; set; }
        public virtual DbSet<ConciliationStatus> ConciliationStatus { get; set; }
        public virtual DbSet<CostCenter> CostCenter { get; set; }
        public virtual DbSet<Currency> Currency { get; set; }
        public virtual DbSet<CustomerInvitationMethodRegister> CustomerInvitationMethodRegister { get; set; }
        public virtual DbSet<CustomerPreferences> CustomerPreferences { get; set; }
        public virtual DbSet<CustomerPreferenceType> CustomerPreferenceType { get; set; }
        public virtual DbSet<CustomerRequests> CustomerRequests { get; set; }
        public virtual DbSet<CustomerRequestStatus> CustomerRequestStatus { get; set; }
        public virtual DbSet<CustomerRequestTypes> CustomerRequestTypes { get; set; }
        public virtual DbSet<Customers> Customers { get; set; }
        public virtual DbSet<CustomersMerchantsFavorites> CustomersMerchantsFavorites { get; set; }
        public virtual DbSet<CustumersComments> CustumersComments { get; set; }
        public virtual DbSet<DashboardAccess> DashboardAccess { get; set; }
        public virtual DbSet<data_anteriores> data_anteriores { get; set; }
        public virtual DbSet<DateClosingErrorLog> DateClosingErrorLog { get; set; }
        public virtual DbSet<Department> Department { get; set; }
        public virtual DbSet<EstablishmenTypes> EstablishmenTypes { get; set; }
        public virtual DbSet<ExtraDataPreset> ExtraDataPreset { get; set; }
        public virtual DbSet<Flags> Flags { get; set; }
        public virtual DbSet<GatewayStatus> GatewayStatus { get; set; }
        public virtual DbSet<importacao_antecipação> importacao_antecipação { get; set; }
        public virtual DbSet<Installations> Installations { get; set; }
        public virtual DbSet<LogicalNumber> LogicalNumber { get; set; }
        public virtual DbSet<LoginRegisterLogs> LoginRegisterLogs { get; set; }
        public virtual DbSet<MarketPlaceAccount> MarketPlaceAccount { get; set; }
        public virtual DbSet<MarketPlaceAccountTransaction> MarketPlaceAccountTransaction { get; set; }
        public virtual DbSet<MarketPlaceAccountTransactionPayment> MarketPlaceAccountTransactionPayment { get; set; }
        public virtual DbSet<MarketPlaceAccountTransactionPaymentMerchant> MarketPlaceAccountTransactionPaymentMerchant { get; set; }
        public virtual DbSet<MarketPlaceAccountTransactionPaymentTransactions> MarketPlaceAccountTransactionPaymentTransactions { get; set; }
        public virtual DbSet<MarketPlaceAccountTransactionPaymentTransactions_bk> MarketPlaceAccountTransactionPaymentTransactions_bk { get; set; }
        public virtual DbSet<MarketPlaceBulkAnticipations> MarketPlaceBulkAnticipations { get; set; }
        public virtual DbSet<MarketPlaceBulkAnticipationsTransactions> MarketPlaceBulkAnticipationsTransactions { get; set; }
        public virtual DbSet<MarketPlaceTransactionType> MarketPlaceTransactionType { get; set; }
        public virtual DbSet<Mcc> Mcc { get; set; }
        public virtual DbSet<Mdr> Mdr { get; set; }
        public virtual DbSet<MdrComposition> MdrComposition { get; set; }
        public virtual DbSet<MdrNegotiation> MdrNegotiation { get; set; }
        public virtual DbSet<MdrOnboarding> MdrOnboarding { get; set; }
        public virtual DbSet<MdrRepresentative> MdrRepresentative { get; set; }
        public virtual DbSet<MdrType> MdrType { get; set; }
        public virtual DbSet<MerchantAccount> MerchantAccount { get; set; }
        public virtual DbSet<MerchantBalance> MerchantBalance { get; set; }
        public virtual DbSet<MerchantBalanceBlocked> MerchantBalanceBlocked { get; set; }
        public virtual DbSet<MerchantBalanceFuture> MerchantBalanceFuture { get; set; }
        public virtual DbSet<MerchantBalanceItem> MerchantBalanceItem { get; set; }
        public virtual DbSet<MerchantBalanceOperation> MerchantBalanceOperation { get; set; }
        public virtual DbSet<MerchantBalanceOperationSale> MerchantBalanceOperationSale { get; set; }
        public virtual DbSet<MerchantBankAccount> MerchantBankAccount { get; set; }
        public virtual DbSet<MerchantCaptureMethod> MerchantCaptureMethod { get; set; }
        public virtual DbSet<MerchantCaptureMethodAntecipation> MerchantCaptureMethodAntecipation { get; set; }
        public virtual DbSet<MerchantCoverImages> MerchantCoverImages { get; set; }
        public virtual DbSet<MerchantDocument> MerchantDocument { get; set; }
        public virtual DbSet<MerchantExtraData> MerchantExtraData { get; set; }
        public virtual DbSet<MerchantFile> MerchantFile { get; set; }
        public virtual DbSet<MerchantGroups> MerchantGroups { get; set; }
        public virtual DbSet<MerchantPayment> MerchantPayment { get; set; }
        public virtual DbSet<MerchantPaymentFrequency> MerchantPaymentFrequency { get; set; }
        public virtual DbSet<MerchantPaymentOperation> MerchantPaymentOperation { get; set; }
        public virtual DbSet<MerchantPaymentPeriod> MerchantPaymentPeriod { get; set; }
        public virtual DbSet<MerchantPaymentStatus> MerchantPaymentStatus { get; set; }
        public virtual DbSet<MerchantPaymentType> MerchantPaymentType { get; set; }
        public virtual DbSet<Merchants> Merchants { get; set; }
        public virtual DbSet<MerchantsRatings> MerchantsRatings { get; set; }
        public virtual DbSet<MerchantStatus> MerchantStatus { get; set; }
        public virtual DbSet<MobileCarrier> MobileCarrier { get; set; }
        public virtual DbSet<MobileCarrierApn> MobileCarrierApn { get; set; }
        public virtual DbSet<MobileSimCard> MobileSimCard { get; set; }
        public virtual DbSet<MobileSimCardHistorical> MobileSimCardHistorical { get; set; }
        public virtual DbSet<MobileStatus> MobileStatus { get; set; }
        public virtual DbSet<MonitoramentoContatos> MonitoramentoContatos { get; set; }
        public virtual DbSet<MovementType> MovementType { get; set; }
        public virtual DbSet<NewParentAuth> NewParentAuth { get; set; }
        public virtual DbSet<OnBoardAction> OnBoardAction { get; set; }
        public virtual DbSet<OnBoardActionTarget> OnBoardActionTarget { get; set; }
        public virtual DbSet<OnBoardActionType> OnBoardActionType { get; set; }
        public virtual DbSet<OnBoardActivity> OnBoardActivity { get; set; }
        public virtual DbSet<OnBoardActivityTarget> OnBoardActivityTarget { get; set; }
        public virtual DbSet<OnBoardActivityType> OnBoardActivityType { get; set; }
        public virtual DbSet<OnboardGroup> OnboardGroup { get; set; }
        public virtual DbSet<OnboardProcess> OnboardProcess { get; set; }
        public virtual DbSet<OnboardRequest> OnboardRequest { get; set; }
        public virtual DbSet<OnboardRequestAction> OnboardRequestAction { get; set; }
        public virtual DbSet<OnboardRequestData> OnboardRequestData { get; set; }
        public virtual DbSet<OnboardRequestFile> OnboardRequestFile { get; set; }
        public virtual DbSet<OnboardRequestNote> OnboardRequestNote { get; set; }
        public virtual DbSet<OnBoardState> OnBoardState { get; set; }
        public virtual DbSet<OnBoardStateTypes> OnBoardStateTypes { get; set; }
        public virtual DbSet<OnboardTarget> OnboardTarget { get; set; }
        public virtual DbSet<OnBoardTransition> OnBoardTransition { get; set; }
        public virtual DbSet<OnBoardTransitionActivity> OnBoardTransitionActivity { get; set; }
        public virtual DbSet<OnboardUser> OnboardUser { get; set; }
        public virtual DbSet<PaymentGateway> PaymentGateway { get; set; }
        public virtual DbSet<PaymentGatewayTransaction> PaymentGatewayTransaction { get; set; }
        public virtual DbSet<PaymentLog> PaymentLog { get; set; }
        public virtual DbSet<PaymentOperation> PaymentOperation { get; set; }
        public virtual DbSet<PhoneRegister> PhoneRegister { get; set; }
        public virtual DbSet<Plan1_> Plan1_ { get; set; }
        public virtual DbSet<PlanConta_> PlanConta_ { get; set; }
        public virtual DbSet<PlataformType> PlataformType { get; set; }
        public virtual DbSet<precos_importacao> precos_importacao { get; set; }
        public virtual DbSet<presage_tran> presage_tran { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<ProductList> ProductList { get; set; }
        public virtual DbSet<RatePlanTypes> RatePlanTypes { get; set; }
        public virtual DbSet<Rental> Rental { get; set; }
        public virtual DbSet<RentalConfiguration> RentalConfiguration { get; set; }
        public virtual DbSet<RentalMdr> RentalMdr { get; set; }
        public virtual DbSet<RentalMdrComposition> RentalMdrComposition { get; set; }
        public virtual DbSet<RentalPeriod> RentalPeriod { get; set; }
        public virtual DbSet<RentalRange> RentalRange { get; set; }
        public virtual DbSet<RentalType> RentalType { get; set; }
        public virtual DbSet<RentEstablishments> RentEstablishments { get; set; }
        public virtual DbSet<RtmFilePayments> RtmFilePayments { get; set; }
        public virtual DbSet<RtmFiles> RtmFiles { get; set; }
        public virtual DbSet<RtmFileTypes> RtmFileTypes { get; set; }
        public virtual DbSet<RtmMovementTypes> RtmMovementTypes { get; set; }
        public virtual DbSet<RtmPaymentErrors> RtmPaymentErrors { get; set; }
        public virtual DbSet<RtmPaymentInstallments> RtmPaymentInstallments { get; set; }
        public virtual DbSet<RtmPayments> RtmPayments { get; set; }
        public virtual DbSet<RtmPaymentStatusHistories> RtmPaymentStatusHistories { get; set; }
        public virtual DbSet<RtmPointOfSaleTypes> RtmPointOfSaleTypes { get; set; }
        public virtual DbSet<RtmStatuses> RtmStatuses { get; set; }
        public virtual DbSet<RtmTransferForms> RtmTransferForms { get; set; }
        public virtual DbSet<Sale> Sale { get; set; }
        public virtual DbSet<Sale_bk> Sale_bk { get; set; }
        public virtual DbSet<sale_teste> sale_teste { get; set; }
        public virtual DbSet<SaleAcquirer> SaleAcquirer { get; set; }
        public virtual DbSet<SaleBoleto> SaleBoleto { get; set; }
        public virtual DbSet<SaleClosing> SaleClosing { get; set; }
        public virtual DbSet<SaleHistory> SaleHistory { get; set; }
        public virtual DbSet<SaleInstallment> SaleInstallment { get; set; }
        public virtual DbSet<SaleInstallment_bk> SaleInstallment_bk { get; set; }
        public virtual DbSet<SaleInstallmentSplits> SaleInstallmentSplits { get; set; }
        public virtual DbSet<SaleMetadata> SaleMetadata { get; set; }
        public virtual DbSet<SaleOrigem> SaleOrigem { get; set; }
        public virtual DbSet<SaleRefused> SaleRefused { get; set; }
        public virtual DbSet<SaleRefusedInstallment> SaleRefusedInstallment { get; set; }
        public virtual DbSet<SaleSplits> SaleSplits { get; set; }
        public virtual DbSet<SaleStatus> SaleStatus { get; set; }
        public virtual DbSet<SaleStatusHistorical> SaleStatusHistorical { get; set; }
        public virtual DbSet<SaleType> SaleType { get; set; }
        public virtual DbSet<SaleWithoutEC> SaleWithoutEC { get; set; }
        public virtual DbSet<SaleWithoutECInstallment> SaleWithoutECInstallment { get; set; }
        public virtual DbSet<ScheduleCommand> ScheduleCommand { get; set; }
        public virtual DbSet<SplitTypes> SplitTypes { get; set; }
        public virtual DbSet<Square> Square { get; set; }
        public virtual DbSet<Stock> Stock { get; set; }
        public virtual DbSet<StoneTransactions> StoneTransactions { get; set; }
        public virtual DbSet<SubAcquirersAccount> SubAcquirersAccount { get; set; }
        public virtual DbSet<TeaserCity> TeaserCity { get; set; }
        public virtual DbSet<TeaserCityCustomer> TeaserCityCustomer { get; set; }
        public virtual DbSet<Terminal> Terminal { get; set; }
        public virtual DbSet<TerminalHistorical> TerminalHistorical { get; set; }
        public virtual DbSet<TerminalManufacturer> TerminalManufacturer { get; set; }
        public virtual DbSet<TerminalModel> TerminalModel { get; set; }
        public virtual DbSet<TerminalPlataform> TerminalPlataform { get; set; }
        public virtual DbSet<TerminalStatus> TerminalStatus { get; set; }
        public virtual DbSet<TerminalType> TerminalType { get; set; }
        public virtual DbSet<TesteQueue> TesteQueue { get; set; }
        public virtual DbSet<Timezone> Timezone { get; set; }
        public virtual DbSet<TimezoneAdjustmentRule> TimezoneAdjustmentRule { get; set; }
        public virtual DbSet<TradeRepresentative> TradeRepresentative { get; set; }
        public virtual DbSet<TradeRepresentativeAccounts> TradeRepresentativeAccounts { get; set; }
        public virtual DbSet<TradeRepresentativeApiKey> TradeRepresentativeApiKey { get; set; }
        public virtual DbSet<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }
        public virtual DbSet<TradeRepresentativeBalances> TradeRepresentativeBalances { get; set; }
        public virtual DbSet<TradeRepresentativeBankAccounts> TradeRepresentativeBankAccounts { get; set; }
        public virtual DbSet<TradeRepresentativeBankAccountTypes> TradeRepresentativeBankAccountTypes { get; set; }
        public virtual DbSet<TradeRepresentativeBrandRates> TradeRepresentativeBrandRates { get; set; }
        public virtual DbSet<TradeRepresentativeClients> TradeRepresentativeClients { get; set; }
        public virtual DbSet<TradeRepresentativeGroup> TradeRepresentativeGroup { get; set; }
        public virtual DbSet<TradeRepresentativeGroupAccount> TradeRepresentativeGroupAccount { get; set; }
        public virtual DbSet<TradeRepresentativeGroupBalance> TradeRepresentativeGroupBalance { get; set; }
        public virtual DbSet<TradeRepresentativeGroupCallUrls> TradeRepresentativeGroupCallUrls { get; set; }
        public virtual DbSet<TradeRepresentativeGroupCost> TradeRepresentativeGroupCost { get; set; }
        public virtual DbSet<TradeRepresentativeGroupMdr> TradeRepresentativeGroupMdr { get; set; }
        public virtual DbSet<TradeRepresentativeGroupMdrHistorical> TradeRepresentativeGroupMdrHistorical { get; set; }
        public virtual DbSet<TradeRepresentativeGroupPortal> TradeRepresentativeGroupPortal { get; set; }
        public virtual DbSet<TradeRepresentativeInvoices> TradeRepresentativeInvoices { get; set; }
        public virtual DbSet<TradeRepresentativeInvoiceStatuses> TradeRepresentativeInvoiceStatuses { get; set; }
        public virtual DbSet<TradeRepresentativeLoginHistories> TradeRepresentativeLoginHistories { get; set; }
        public virtual DbSet<TradeRepresentativeLogs> TradeRepresentativeLogs { get; set; }
        public virtual DbSet<TradeRepresentativeNotifications> TradeRepresentativeNotifications { get; set; }
        public virtual DbSet<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }
        public virtual DbSet<TradeRepresentativePayments> TradeRepresentativePayments { get; set; }
        public virtual DbSet<TradeRepresentativePaymentStatuses> TradeRepresentativePaymentStatuses { get; set; }
        public virtual DbSet<TradeRepresentativePaymentStatusHistories> TradeRepresentativePaymentStatusHistories { get; set; }
        public virtual DbSet<TradeRepresentativePlanBrandRates> TradeRepresentativePlanBrandRates { get; set; }
        public virtual DbSet<TradeRepresentativePlans> TradeRepresentativePlans { get; set; }
        public virtual DbSet<TradeRepresentativePortalApiKeys> TradeRepresentativePortalApiKeys { get; set; }
        public virtual DbSet<TradeRepresentativeRates> TradeRepresentativeRates { get; set; }
        public virtual DbSet<TradeRepresentativeRateTypes> TradeRepresentativeRateTypes { get; set; }
        public virtual DbSet<TradeRepresentativeTokens> TradeRepresentativeTokens { get; set; }
        public virtual DbSet<TradeRepresentativeTokenTypes> TradeRepresentativeTokenTypes { get; set; }
        public virtual DbSet<TradeRepresentativeTypes> TradeRepresentativeTypes { get; set; }
        public virtual DbSet<TransactionProfile> TransactionProfile { get; set; }
        public virtual DbSet<TransactionProfileBrand> TransactionProfileBrand { get; set; }
        public virtual DbSet<TransactionsConciliationLog> TransactionsConciliationLog { get; set; }
        public virtual DbSet<TypeSalePaymentPrevision> TypeSalePaymentPrevision { get; set; }
        public virtual DbSet<UrContasBancarias> UrContasBancarias { get; set; }
        public virtual DbSet<UrPagamentoChargeback> UrPagamentoChargeback { get; set; }
        public virtual DbSet<UrPagamentoErro> UrPagamentoErro { get; set; }
        public virtual DbSet<UrPagamentos> UrPagamentos { get; set; }
        public virtual DbSet<UrPagamentoStatus> UrPagamentoStatus { get; set; }
        public virtual DbSet<UrParcelas> UrParcelas { get; set; }
        public virtual DbSet<UserAuth> UserAuth { get; set; }
        public virtual DbSet<UserAuthDetails> UserAuthDetails { get; set; }
        public virtual DbSet<UserAuthRole> UserAuthRole { get; set; }
        public virtual DbSet<UserAuthRolePermissionGroup> UserAuthRolePermissionGroup { get; set; }
        public virtual DbSet<ZipCodes> ZipCodes { get; set; }
        public virtual DbSet<cartao_fraude_elo_um> cartao_fraude_elo_um { get; set; }
        public virtual DbSet<cbe> cbe { get; set; }
        public virtual DbSet<fraude_cielo_22> fraude_cielo_22 { get; set; }
        public virtual DbSet<fraude_elo> fraude_elo { get; set; }
        public virtual DbSet<fraude_master> fraude_master { get; set; }
        public virtual DbSet<fraude_master_1> fraude_master_1 { get; set; }
        public virtual DbSet<fraude_santander> fraude_santander { get; set; }
        public virtual DbSet<ParcelasBackup_20_06_2024> ParcelasBackup_20_06_2024 { get; set; }
        public virtual DbSet<UrPagamentosBk> UrPagamentosBk { get; set; }
        public virtual DbSet<UrPagamentosBk1007> UrPagamentosBk1007 { get; set; }
        public virtual DbSet<UrParcelasBk> UrParcelasBk { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountSaleMerchant>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Acquirer>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Acquirer>()
                .Property(e => e.Icon)
                .IsUnicode(false);

            modelBuilder.Entity<Acquirer>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<Acquirer>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<Acquirer>()
                .HasMany(e => e.Sale)
                .WithRequired(e => e.Acquirer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Acquirer>()
                .HasMany(e => e.SaleAcquirer)
                .WithRequired(e => e.Acquirer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Acquirer>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.Acquirer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Acquirer>()
                .HasMany(e => e.SaleWithoutEC)
                .WithRequired(e => e.Acquirer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AcquirerCode>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerCode>()
                .Property(e => e.MinMonthlyPayment)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AcquirerCode>()
                .Property(e => e.MaxMonthlyPayment)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AcquirerCode>()
                .Property(e => e.Apikey)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerCode>()
                .HasMany(e => e.AcquirerCodeMcc)
                .WithRequired(e => e.AcquirerCode)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AcquirerCode>()
                .HasMany(e => e.AcquirerCodeTaxes)
                .WithRequired(e => e.AcquirerCode)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AcquirerCodeTaxes>()
                .Property(e => e.Tax)
                .HasPrecision(14, 9);

            modelBuilder.Entity<AcquirerHostResponse>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerHostResponse>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerHostResponse>()
                .HasMany(e => e.PaymentGatewayTransaction)
                .WithOptional(e => e.AcquirerHostResponse)
                .HasForeignKey(e => e.HostResponseId);

            modelBuilder.Entity<AcquirerMerchantCode>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerMerchantCode>()
                .Property(e => e.Logical)
                .IsUnicode(false);

            modelBuilder.Entity<AcquirerMerchantCode>()
                .Property(e => e.MccCode)
                .IsUnicode(false);

            modelBuilder.Entity<ActingStates>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ActingStates>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Line)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoRegistro)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoEstabelecimento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NsuHostDaTransacao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.TipoDeLancamento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.DataDeLancamento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.TipoDoProduto)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.MeioDeCaptura)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBrutoDaVenda)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorDoDesconto)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiquidoDaVenda)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NumeroDoCartao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NumeroDaParcela)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NumeroTotalDeParcelas)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NSUHostDaParcela)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBrutoDaParcela)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValordoDescontoDaParcela)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiquidoDaParcela)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Banco)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Conta)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDeAutorizacao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDaBandeira)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoProduto)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorTxInterchange)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorTxAdministracao)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorTxInterchangeParcela)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorTxAdministracaoParcela)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorRedutorMultiFronteira)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorTxdeAntecipacao)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiquidoAntecipado)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.TipoDeTransacao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoPedido)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.SiglaPais)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NumerodeTerminal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.IdEnvelope)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Trace)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ContaDePagamento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.IdentificacaoFinanceiraDoPayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.IdentificacaoAntecipacaoDoPayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.IdentificacaoPagamentoDoPayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoComercioPayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoFilialPayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.MccCode)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.SegregacaoAdquirentePayware)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NsuHostTerminal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Reservado)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Nseq)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.HorarioDaTransacao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.TipoDeAjuste)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodigoDoAjuste)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.DescricaoDoMotivoDoAjuste)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBruto)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiq)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.Filler)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NSUHostOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NSUHost)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBrutoCancelamento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBrutoParcelaCancelamento)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorDescontoComissao)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiquidoCancelamento)
                .HasPrecision(20, 9);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorBrutoTransacaoOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorLiquidoTransacaoOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.ValorComissaoOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.NumeroDaParcelasTransacaoOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFileItems>()
                .Property(e => e.CodAutorizacaoTrasacaoOriginal)
                .IsUnicode(false);

            modelBuilder.Entity<AdiqFiles>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<AntecipationRequest>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<AntecipationRequest>()
                .HasMany(e => e.SaleInstallment)
                .WithMany(e => e.AntecipationRequest)
                .Map(m => m.ToTable("AntecipationRequest_SaleInstallment").MapLeftKey("AntecipationRequestId").MapRightKey("InstallmentId"));

            modelBuilder.Entity<AntecipationRequestStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<AntecipationRequestStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<AntecipationRequestStatus>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.RefExterna)
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ICParticipante)
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.UsuarioFinalRecebedor)
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.Arranjo)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.Titular)
                .IsUnicode(false);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ValorBrutoTotal)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ValorConstituidoTotal)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ValorConstituidoPreContratado)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ValorLiquidadoPosContratada)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap09>()
                .Property(e => e.ValorTotalEfeitosDeContrato)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap09>()
                .HasMany(e => e.Ap09Error)
                .WithRequired(e => e.Ap09)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap09Error>()
                .Property(e => e.Message)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1>()
                .HasMany(e => e.Ap1Error)
                .WithRequired(e => e.Ap1)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.RefExterna)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.Icparticipante)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.Protocolo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.ValorBrutoTotal)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.ValorConstituidoTotal)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.ValorConstituidoPreContratado)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.ValorLiquidadoPosContratada)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap10>()
                .Property(e => e.ValorTotalDosEfeitosDeContrato)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Ap10>()
                .HasMany(e => e.Ap10Error)
                .WithRequired(e => e.Ap10)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap10B>()
                .Property(e => e.RefExterna)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10B>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10B>()
                .Property(e => e.Icparticipante)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10B>()
                .Property(e => e.DocEc)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10B>()
                .Property(e => e.Protocolo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10B>()
                .HasMany(e => e.Ap10BError)
                .WithRequired(e => e.Ap10B)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap10B>()
                .HasMany(e => e.Ap10BLiquidacao)
                .WithRequired(e => e.Ap10B)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap10BError>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10BError>()
                .Property(e => e.ErrorCode)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10Error>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<Ap10Error>()
                .Property(e => e.ErrorCode)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Error>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Error>()
                .Property(e => e.ErrorCode)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Status>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Status>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Status>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<Ap1Status>()
                .HasMany(e => e.Ap1)
                .WithRequired(e => e.Ap1Status)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap25>()
                .Property(e => e.RefExterna)
                .IsUnicode(false);

            modelBuilder.Entity<Ap25>()
                .Property(e => e.Icparticipante)
                .IsUnicode(false);

            modelBuilder.Entity<Ap25>()
                .Property(e => e.Protocolo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap25>()
                .HasMany(e => e.Ap25Error)
                .WithRequired(e => e.Ap25)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap25Error>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<Ap25Error>()
                .Property(e => e.ErrorCode)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.DocSub)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.ConstunidadeRecebivel)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.UsuFinalRecebedor)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .Property(e => e.DocTitularRecebivel)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8>()
                .HasMany(e => e.Ap8EfeitosContrato)
                .WithRequired(e => e.Ap8)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.Protocolo)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.IndicadorEfeitoContrato)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.DocEntidadeRegistradora)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.TipoEfeito)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.DocBeneficiario)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.RegrasDivisao)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.ValorComprometido)
                .HasPrecision(20, 9);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.NrDocTitularDomicilio)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.TipoConta)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.ISPB)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.DigAgencia)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.Conta)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.DigConta)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<Ap8EfeitosContrato>()
                .Property(e => e.ValorPago)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Ap8RunHistory>()
                .Property(e => e.RunFile)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.Id)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.UserAuthId)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.Environment)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.KeyType)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.Notes)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.RefIdStr)
                .IsUnicode(false);

            modelBuilder.Entity<ApiKey>()
                .Property(e => e.Meta)
                .IsUnicode(false);

            modelBuilder.Entity<Apps>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Apps>()
                .HasMany(e => e.AppsCaptureType)
                .WithRequired(e => e.Apps)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AppsCaptureType>()
                .Property(e => e.CashbackTransactionCost)
                .HasPrecision(14, 9);

            modelBuilder.Entity<AppsCaptureType>()
                .Property(e => e.CashbackTransactionSpread)
                .HasPrecision(14, 9);

            modelBuilder.Entity<AzureSQLMaintenanceCMDQueue>()
                .Property(e => e.ExtraInfo)
                .IsUnicode(false);

            modelBuilder.Entity<AzureSQLMaintenanceLog>()
                .Property(e => e.command)
                .IsUnicode(false);

            modelBuilder.Entity<AzureSQLMaintenanceLog>()
                .Property(e => e.ExtraInfo)
                .IsUnicode(false);

            modelBuilder.Entity<AzureSQLMaintenanceLog>()
                .Property(e => e.StatusMessage)
                .IsUnicode(false);

            modelBuilder.Entity<BalanceTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<BalanceTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<BalanceTypes>()
                .HasMany(e => e.TradeRepresentativeBalances)
                .WithRequired(e => e.BalanceTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<Bank>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Bank>()
                .Property(e => e.Ispbcode)
                .IsUnicode(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.AdiqFileItems)
                .WithOptional(e => e.Bank)
                .HasForeignKey(e => e.Banco);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.ClientMerchantOnboardingBankAccounts)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.TradeRepresentativePayments)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.BankAccount)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.BoletoMdr)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.MerchantBankAccount)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.MerchantPaymentOperation)
                .WithOptional(e => e.Bank)
                .HasForeignKey(e => e.SourceBankId);

            modelBuilder.Entity<Bank>()
                .HasMany(e => e.SaleBoleto)
                .WithRequired(e => e.Bank)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.FTPUser)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.FTPKey)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.FTPFolder)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.AccountDigit)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.AgencyNumber)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.AgencyDigit)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.Convenio)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .Property(e => e.Host)
                .IsUnicode(false);

            modelBuilder.Entity<BankAccount>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.BankAccount)
                .HasForeignKey(e => e.LiquidationBankAccountId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BankAccount>()
                .HasMany(e => e.BankFileConfiguration)
                .WithOptional(e => e.BankAccount)
                .HasForeignKey(e => e.BankAccountDefaultId);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.ConfiguratedBy)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.FirstCuttingLiquidation)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.SecondCuttingLiquidationAndAntecipation)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.ZipCode)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.StreetNumber)
                .IsUnicode(false);

            modelBuilder.Entity<BankFileConfiguration>()
                .Property(e => e.Street)
                .IsUnicode(false);

            modelBuilder.Entity<BankFiles>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<BankFiles>()
                .Property(e => e.SendBy)
                .IsUnicode(false);

            modelBuilder.Entity<BankFiles>()
                .Property(e => e.FTPPath)
                .IsUnicode(false);

            modelBuilder.Entity<BankFiles>()
                .Property(e => e.StoragePath)
                .IsUnicode(false);

            modelBuilder.Entity<BankFiles>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<BoletoMdr>()
                .Property(e => e.PercentageRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<BoletoMdr>()
                .Property(e => e.FlatRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<BoletoMdr>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<BoletoMdr>()
                .HasMany(e => e.BoletoNegotiation)
                .WithRequired(e => e.BoletoMdr)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BoletoNegotiation>()
                .Property(e => e.FlatRateDiscount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<BoletoNegotiation>()
                .Property(e => e.PercentageRateDiscount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<BoletoNegotiation>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<BoletoNegotiation>()
                .HasMany(e => e.SaleBoleto)
                .WithRequired(e => e.BoletoNegotiation)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Brand>()
                .Property(e => e.Icon)
                .IsUnicode(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.AcquirerCodeTaxes)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.ClientMerchantOnboardingCaptureMethodRates)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.TradeRepresentativePlanBrandRates)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.TradeRepresentativeBrandRates)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.MdrOnboarding)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.MdrNegotiation)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.Sale)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.SaleAcquirer)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.SaleWithoutEC)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.TradeRepresentativeGroupMdr)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Brand>()
                .HasMany(e => e.TransactionProfileBrand)
                .WithRequired(e => e.Brand)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BS2Token>()
                .Property(e => e.AccessToken)
                .IsUnicode(false);

            modelBuilder.Entity<BS2Token>()
                .Property(e => e.TokenType)
                .IsUnicode(false);

            modelBuilder.Entity<BS2Token>()
                .Property(e => e.RefreshToken)
                .IsUnicode(false);

            modelBuilder.Entity<BS2Token>()
                .Property(e => e.Scope)
                .IsUnicode(false);

            modelBuilder.Entity<BS2Token>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CacheEntry>()
                .Property(e => e.Id)
                .IsUnicode(false);

            modelBuilder.Entity<CacheEntry>()
                .Property(e => e.Data)
                .IsUnicode(false);

            modelBuilder.Entity<CalendarHolidays>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<CalendarHolidays>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<CalendarHolidays>()
                .Property(e => e.HolidayName)
                .IsUnicode(false);

            modelBuilder.Entity<CalendarHolidays>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals>()
                .Property(e => e.Subkey)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals>()
                .Property(e => e.LogicalNumberId)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals>()
                .Property(e => e.PlataformId)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals_bkp>()
                .Property(e => e.Subkey)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals_bkp>()
                .Property(e => e.LogicalNumberId)
                .IsUnicode(false);

            modelBuilder.Entity<CaptureMethodTerminals_bkp>()
                .Property(e => e.PlataformId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccount>()
                .Property(e => e.WaitingFunds)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccount>()
                .Property(e => e.Available)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccount>()
                .Property(e => e.Transferred)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccount>()
                .Property(e => e.LockedFunds)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccount>()
                .HasMany(e => e.CashBackAccountTransaction)
                .WithRequired(e => e.CashBackAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.DebitAmount)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.DayBalance)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.AccountBalance)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.OperationCode)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.CashBackTransactionTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.DebitBalance)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.CrediCardDebit)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.CashBackId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.NatureOperation)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .Property(e => e.CashbackReceived)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .HasMany(e => e.CashBackAccountTransactionMerchant)
                .WithOptional(e => e.CashBackAccountTransaction)
                .WillCascadeOnDelete();

            modelBuilder.Entity<CashBackAccountTransaction>()
                .HasMany(e => e.CashBackAccountTransactionParcel)
                .WithOptional(e => e.CashBackAccountTransaction)
                .WillCascadeOnDelete();

            modelBuilder.Entity<CashBackAccountTransaction>()
                .HasMany(e => e.CashbackAccountTransactionProducts)
                .WithRequired(e => e.CashBackAccountTransaction)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackAccountTransaction>()
                .HasOptional(e => e.CashbackAccountTransactionRating)
                .WithRequired(e => e.CashBackAccountTransaction);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.PaymentCode)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.Bin)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.Last4)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.CardHolder)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.Expirantion_date)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.FinancialInstitution)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionData>()
                .HasMany(e => e.CashBackDailyTransactionByCustomer)
                .WithRequired(e => e.CashBackAccountTransactionData)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.PaymentCode)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.Bin)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.Last4)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.CardHolder)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.Expirantion_date)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionDataUnregistered>()
                .Property(e => e.FinancialInstitution)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionMerchant>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionParcel>()
                .Property(e => e.CashbackValue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionParcel>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionParcelUnregistered>()
                .Property(e => e.CashbackValue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionParcelUnregistered>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.ProductAppDescription)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.ProductValue)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.ProductCashbackTotal)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.CashbackPercentage)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.BeblueCashbackPercentage)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackAccountTransactionProducts>()
                .Property(e => e.PercentageProvider)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackAccountTransactionRating>()
                .Property(e => e.Commentary)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAccountTransactionRating>()
                .Property(e => e.AverageRating)
                .HasPrecision(2, 2);

            modelBuilder.Entity<CashbackAccountTransactionRating>()
                .HasMany(e => e.CashbackAccountTransactionRatingTags)
                .WithRequired(e => e.CashbackAccountTransactionRating)
                .HasForeignKey(e => e.CashbackAccountTransactionRatingId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackAccountTransactionRatingTags>()
                .Property(e => e.Tag)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.DebitAmount)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.DayBalance)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.AccountBalance)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.OperationCode)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.DebitBalance)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.CrediCardDebit)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.CashBackId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 6);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.NatureOperation)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.CashbackReceived)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .Property(e => e.CashBackTransactionTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransactionUnregistered>()
                .HasMany(e => e.CashBackAccountTransactionParcelUnregistered)
                .WithOptional(e => e.CashBackAccountTransactionUnregistered)
                .WillCascadeOnDelete();

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.CustomerTransferedId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.FormatedPhone)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.PhoneDDD)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackAccountTransferer>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAnswer>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackAnswer>()
                .Property(e => e.Answer)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackDailyTransactionByCustomer>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.DefaultAmountIndicated)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.DefaultRegisteredAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.StatementDescription)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.CashBackTransactionTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteLink>()
                .HasMany(e => e.CashbackInviteLinkCustomers)
                .WithRequired(e => e.CashbackInviteLink)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackInviteLinkCustomers>()
                .Property(e => e.Referer)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackInviteRedeem>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackInvites>()
                .Property(e => e.Invitelink)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackInvites>()
                .HasMany(e => e.CashBackInviteFriends)
                .WithRequired(e => e.CashBackInvites)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackInvites>()
                .HasMany(e => e.CashbackInviteRedeem)
                .WithRequired(e => e.CashBackInvites)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackMerchantsTags>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackMerchantsTags>()
                .Property(e => e.Path)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackMerchantsTags>()
                .Property(e => e.BreadCrumbDescription)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackMerchantsTags>()
                .HasMany(e => e.CashBackMerchantsTags1)
                .WithOptional(e => e.CashBackMerchantsTags2)
                .HasForeignKey(e => e.ParentId);

            modelBuilder.Entity<CashbackPlan>()
                .Property(e => e.CashbackPlanName)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackPlan>()
                .Property(e => e.InviterValue)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackPlan>()
                .Property(e => e.ReceiverValue)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackPlanCustomer>()
                .Property(e => e.TaxInviterId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackPlanCustomer>()
                .Property(e => e.InviterValue)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackPlanCustomer>()
                .Property(e => e.ReceiverValue)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackPlanInvitation>()
                .Property(e => e.TaxInviterId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackPlanInvitation>()
                .Property(e => e.TaxReceiverId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.Value)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.CashbackPercentage)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.BeblueCashbackPercentage)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.PercentageProvider)
                .HasPrecision(14, 5);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.ListTag)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProductMerchant>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProductMerchant>()
                .HasMany(e => e.CashbackAccountTransactionProducts)
                .WithRequired(e => e.CashbackProductMerchant)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.ProviderName)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.SiteName)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.SubTitle)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Image)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.LogoTipo)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.BaseColor)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.FrontColor)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Favicon)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.EmailDomain)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Phone)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.UniqueTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Host)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.Subdomain)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.EmailName)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.TwilioAccountSid)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.TwilioAuthToken)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.TwilioFromNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.SendGridUserName)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.SendGridPassword)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProvider>()
                .Property(e => e.SallerCashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashbackProvider>()
                .HasMany(e => e.CashbackProviderCustomers)
                .WithRequired(e => e.CashbackProvider)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackProviderCustomers>()
                .Property(e => e.Pin)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProviderCustomers>()
                .Property(e => e.PinFingerprint)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProviderCustomers>()
                .Property(e => e.CurrentDevice)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackProviderCustomers>()
                .Property(e => e.Invitelink)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .Property(e => e.Question)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .Property(e => e.Icons)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .Property(e => e.Answer)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackQuestion>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.CashbackQuestion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackQuestion>()
                .HasMany(e => e.CashbackSurveyQuestion)
                .WithRequired(e => e.CashbackQuestion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackSurvey>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackSurvey>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.CashbackSurvey)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackSurvey>()
                .HasMany(e => e.CashbackSurveyQuestion)
                .WithRequired(e => e.CashbackSurvey)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackSurveyQuestion>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.CashbackSurveyQuestion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackSurveySent>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackSurveySent>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.CashbackSurveySent)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackTransactionType>()
                .Property(e => e.CashBackTransactionTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackTransactionType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashBackTransactionType>()
                .Property(e => e.AdditionalValue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CashBackTransactionType>()
                .HasMany(e => e.CashBackAccountTransaction)
                .WithRequired(e => e.CashBackTransactionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackTransactionType>()
                .HasMany(e => e.CashBackAccountTransactionUnregistered)
                .WithRequired(e => e.CashBackTransactionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashBackTransactionType>()
                .HasMany(e => e.CashbackInviteLink)
                .WithRequired(e => e.CashBackTransactionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.FooterDescription)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CashbackVoucher>()
                .HasMany(e => e.CashbackVoucherCustomer)
                .WithRequired(e => e.CashbackVoucher)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CashbackVoucherCustomer>()
                .Property(e => e.OperationCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.Protocol)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.EffectsIndicator)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.EntityRegisterTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.RecipientTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.CommitedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.AccountPaymentTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.AccountType)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.ISPB)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.Branch)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.BranchCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CercAppliedEffects>()
                .Property(e => e.AccountCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercContractEffects>()
                .Property(e => e.AcquirerTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercContractEffects>()
                .Property(e => e.FinalReceiverUser)
                .IsUnicode(false);

            modelBuilder.Entity<CercContractEffects>()
                .Property(e => e.BrandArrangement)
                .IsUnicode(false);

            modelBuilder.Entity<CercContractEffects>()
                .Property(e => e.URHolderTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercContractEffects>()
                .HasMany(e => e.CercAppliedEffects)
                .WithRequired(e => e.CercContractEffects)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CercFiles>()
                .Property(e => e.Nome)
                .IsUnicode(false);

            modelBuilder.Entity<CercFiles>()
                .HasMany(e => e.CercFilesError)
                .WithRequired(e => e.CercFiles)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CercFilesError>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<CercFileStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<CercFileStatus>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<CercFileStatus>()
                .HasMany(e => e.CercFiles)
                .WithRequired(e => e.CercFileStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.AccountTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.ISPB)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.BankCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.BranchNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.BranchCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.AccountCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.CercAccountType)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.AmountUr)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercUrAccounts>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.UrStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.UrCode)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.UrCodeHash)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.BrandArrangement)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.FileType)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.GrossAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.RefuseReason)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.NetAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.AntecipationAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .Property(e => e.AzureStorageFilePath)
                .IsUnicode(false);

            modelBuilder.Entity<CercUrs>()
                .HasMany(e => e.CercContractEffects)
                .WithRequired(e => e.CercUrs)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CercUrs>()
                .HasMany(e => e.CercUrAccounts)
                .WithRequired(e => e.CercUrs)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CercUrs>()
                .HasMany(e => e.CercUrInstallments)
                .WithRequired(e => e.CercUrs)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.SignerName)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.SignerTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.SignerEmail)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.SignerKey)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.DocumentKey)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.RequestSignatureKey)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.DocumentPath)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.RawDocumentUrl)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.SignedDocumentUrl)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.RequestName)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .Property(e => e.ErrorMessages)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .HasMany(e => e.ClickSignDocumentStatusHistories)
                .WithRequired(e => e.ClickSignDocuments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClickSignDocuments>()
                .HasMany(e => e.ClientMerchantOnboardings)
                .WithOptional(e => e.ClickSignDocuments)
                .HasForeignKey(e => e.LastClickSignDocumentId);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .Property(e => e.Group)
                .IsUnicode(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .HasMany(e => e.ClickSignDocuments)
                .WithRequired(e => e.ClickSignDocumentStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClickSignDocumentStatuses>()
                .HasMany(e => e.ClickSignDocumentStatusHistories)
                .WithRequired(e => e.ClickSignDocumentStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Phone)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.UniqueTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.LogoUrl)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Instance)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Host)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Subdomain)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.ClientCode)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.ApiKey)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.ApiActive)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.CompanyName)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.BaseColor)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.BannerUrl)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.BackgroundColor)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Logo)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.BannerLoginUrl)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.BaseLoginColor)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.MaskContract)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Agency)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Account)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.DigitAgency)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.DigitAccount)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Wallet)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Instructions)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.TaxAccount)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.MyNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.DigitMyNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .Property(e => e.Agreement)
                .IsUnicode(false);

            modelBuilder.Entity<Client>()
                .HasMany(e => e.CashbackProvider)
                .WithRequired(e => e.Client)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Client>()
                .HasMany(e => e.MarketPlaceAccount)
                .WithRequired(e => e.Client)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Client>()
                .HasMany(e => e.SubAcquirersAccount)
                .WithRequired(e => e.Client)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.PostalCode)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.Street)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.State)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.AddressNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAddresses>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.AliasAccountId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.CorrelationId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.AliasOnboardingId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.AliasCustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.Branch)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .Property(e => e.AccountDigit)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAlias>()
                .HasMany(e => e.ClientMerchantAliasError)
                .WithRequired(e => e.ClientMerchantAlias)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantAliasError>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAliasStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAliasStatus>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantAliasStatus>()
                .HasMany(e => e.ClientMerchantAlias)
                .WithRequired(e => e.ClientMerchantAliasStatus)
                .HasForeignKey(e => e.StatusAccountAliasId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantCancelHistory>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantCancelHistory>()
                .Property(e => e.WaitingAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ClientMerchantCancelHistory>()
                .Property(e => e.ProcessingAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ClientMerchantGroups>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CnpjId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CnpjStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CnpjUrlDashboard)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CpfId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CpfStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.CpfUrlDashboard)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .Property(e => e.AutomaticVerificationId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantKycs>()
                .HasMany(e => e.ClientMerchants)
                .WithOptional(e => e.CLientMerchantKycs)
                .HasForeignKey(e => e.CLientMerchantKycId);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.Amount)
                .HasPrecision(25, 9);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.Fee)
                .HasPrecision(25, 9);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.LinkUrl)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.AmountPaid)
                .HasPrecision(25, 9);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLink>()
                .Property(e => e.CustomerName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLoginHistories>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLoginHistories>()
                .Property(e => e.IpAddress)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLogs>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLogs>()
                .Property(e => e.Message)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLogs>()
                .Property(e => e.RecordId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantLogs>()
                .Property(e => e.User)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantNote>()
                .Property(e => e.Por)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantNote>()
                .Property(e => e.Note)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantNote>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.Street)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.StreetNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.State)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAddresses>()
                .Property(e => e.Postalcode)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAdms>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAdms>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAdms>()
                .Property(e => e.EmailAddress)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingAdms>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.LegalTaxName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.Branch)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.BranchDigit)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.Account)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccounts>()
                .Property(e => e.AccountDigit)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccountTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccountTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingBankAccountTypes>()
                .HasMany(e => e.ClientMerchantOnboardingBankAccounts)
                .WithRequired(e => e.ClientMerchantOnboardingBankAccountTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingBaseRates>()
                .Property(e => e.AutomaticAntecipationRate)
                .HasPrecision(4, 3);

            modelBuilder.Entity<ClientMerchantOnboardingBaseRates>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(4, 3);

            modelBuilder.Entity<ClientMerchantOnboardingBaseRates>()
                .Property(e => e.MinimumDebit)
                .HasPrecision(4, 3);

            modelBuilder.Entity<ClientMerchantOnboardingBaseRates>()
                .Property(e => e.MinimumPix)
                .HasPrecision(4, 3);

            modelBuilder.Entity<ClientMerchantOnboardingCaptureMethodRates>()
                .Property(e => e.Rate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantOnboardingCaptureMethodRates>()
                .Property(e => e.FinalRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantOnboardingCaptureMethods>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantOnboardingCaptureMethods>()
                .Property(e => e.AutomaticAntecipationRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantOnboardingCaptureMethods>()
                .HasMany(e => e.ClientMerchantOnboardingCaptureMethodRates)
                .WithRequired(e => e.ClientMerchantOnboardingCaptureMethods)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocuments>()
                .Property(e => e.DownloadUrl)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocuments>()
                .Property(e => e.OriginalFileName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocuments>()
                .Property(e => e.ContentType)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocuments>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentStatuses>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentStatuses>()
                .HasMany(e => e.ClientMerchantOnboardingDocuments)
                .WithRequired(e => e.ClientMerchantOnboardingDocumentStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingDocumentTypes>()
                .HasMany(e => e.ClientMerchantOnboardingDocuments)
                .WithRequired(e => e.ClientMerchantOnboardingDocumentTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingHistories>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingHistories>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CnpjId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CnpjStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CnpjUrlDashboard)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CpfId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CpfStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.CpfUrlDashboard)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .Property(e => e.AutomaticVerificationId)
                .IsUnicode(false);

            modelBuilder.Entity<CLientMerchantOnboardingKycs>()
                .HasMany(e => e.ClientMerchantOnboardings)
                .WithOptional(e => e.CLientMerchantOnboardingKycs)
                .HasForeignKey(e => e.CLientMerchantOnboardingKycId);

            modelBuilder.Entity<ClientMerchantOnboardingPendindSteps>()
                .Property(e => e.Step)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingPhones>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.LegalName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.SoftDescription)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.EmailAddress)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.ContractNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.Obs)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.RentValue)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.DescriptionRejectedDocumentsType)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.Cnae)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.LineOfBusiness)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.TotalRevenueYear)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.MonthlyRevenue)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.AvarageRevenue)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.SocialProfile)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .Property(e => e.TrackingCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClickSignDocuments1)
                .WithRequired(e => e.ClientMerchantOnboardings1)
                .HasForeignKey(e => e.ClientMerchantOnboardingId);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingAddresses)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingAdms)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingBankAccounts)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingCaptureMethods)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingDocuments)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingHistories)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.CLientMerchantOnboardingKycs1)
                .WithRequired(e => e.ClientMerchantOnboardings1)
                .HasForeignKey(e => e.ClientMerchantOnboardingId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingPendindSteps)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingPhones)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardings>()
                .HasMany(e => e.ClientMerchantOnboardingStepHistories)
                .WithRequired(e => e.ClientMerchantOnboardings)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingStepHistories>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingStepHistories>()
                .Property(e => e.UpdatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .HasMany(e => e.ClientMerchantOnboardings)
                .WithRequired(e => e.ClientMerchantOnboardingSteps)
                .HasForeignKey(e => e.LastOnboardingStepId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .HasMany(e => e.ClientMerchantOnboardingStepHistories)
                .WithRequired(e => e.ClientMerchantOnboardingSteps)
                .HasForeignKey(e => e.NewClientMerchantOnboardingStepId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardingSteps>()
                .HasMany(e => e.ClientMerchantOnboardingStepHistories1)
                .WithRequired(e => e.ClientMerchantOnboardingSteps1)
                .HasForeignKey(e => e.OldClientMerchantOnboardingStepId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.Result)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.ReportId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.Canal)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantOnboardReport>()
                .Property(e => e.Validation)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Phone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.CellPhone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Percentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.AddrLine1)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.AddrLine2)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPartner>()
                .Property(e => e.ZipCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPercentageRates>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.Phone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.CellPhone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantPortalUsers>()
                .Property(e => e.PasswordHash)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.LegalTaxName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.AgencyNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.AgencyVerificationCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.AccountVerificationCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceiverBanckAccount>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.Phone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.CellPhone)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantReceivers>()
                .Property(e => e.Nickname)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.AddrLine1)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.AddrLine2)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Category)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.WebSite)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.AdmEmail)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Subkey)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.AccessCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ConversionCampaignRevenue)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ConversionCampaignIndication)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.LegalTaxName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ZipCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.SoftDescriptor)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ContactName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.OBS)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.DayOfPaymentCron)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.MinValueLiquidation)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.RefCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.ContractNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.LiquidationType)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PortalAcceptedLocation)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PortalAcceptedIp)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PortalAcceptedName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PortalAcceptedTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PortalAcceptedBrowser)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.DefaultValueLiquidation)
                .HasPrecision(18, 5);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.DefaultMinimumTariffAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.IdWallConsult)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.CercStatus)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.RateAntecipation)
                .HasPrecision(4, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.MerchantCaptureMethod)
                .HasPrecision(20, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.CodigoCnae)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.RamoDeAtividade)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.PerfilRedeSocial)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.FaturamentoMensal)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.VolumeFaturamentoDosUltimosTresAnos)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.TicketMedio)
                .HasPrecision(15, 2);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.TrackingCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .Property(e => e.MothersName)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.AccountSaleMerchant)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ActingStates)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.AntecipationRequest)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.Ap1)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.Ap8)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.CercUrs)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantAddresses)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantAlias)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantCancelHistory)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantGroups)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.CLientMerchantKycs1)
                .WithRequired(e => e.ClientMerchants1)
                .HasForeignKey(e => e.ClientMerchantId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantLink)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantLoginHistories)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantLogs)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantNote)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantOnboardReport)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantSignContracts)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.TradeRepresentativePayments)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsHotDeals)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsRatesMdr)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasOptional(e => e.ClientMerchantsRatingValues)
                .WithRequired(e => e.ClientMerchants);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsRental)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasOptional(e => e.ClientMerchantsSellerCommission)
                .WithRequired(e => e.ClientMerchants);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsTransaction)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsTransactions)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantWorkingHours)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.CustomersMerchantsFavorites)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.Installations)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MarketPlaceAccountTransaction)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MarketPlaceAccountTransactionPaymentMerchant)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MarketPlaceAccountTransactionPaymentTransactions)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MarketPlaceBulkAnticipations)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantAccount)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantBalance)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantBalanceFuture)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantBankAccount)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantCaptureMethodAntecipation)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantExtraData)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantFile)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantPayment)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MerchantPaymentFrequency)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.MobileSimCardHistorical)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.Rental)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.RentEstablishments)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.Sale)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.SaleBoleto)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.ClientMerchants)
                .HasForeignKey(e => e.MasterId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.SaleSplits1)
                .WithRequired(e => e.ClientMerchants1)
                .HasForeignKey(e => e.ParticipantId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.TerminalHistorical)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.TradeRepresentativeClients)
                .WithRequired(e => e.ClientMerchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchants>()
                .HasMany(e => e.ClientMerchantsTags)
                .WithOptional(e => e.ClientMerchants)
                .WillCascadeOnDelete();

            modelBuilder.Entity<ClientMerchantsActiveBlacklist>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsAttributes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsAttributes>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsAttributes>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsBranch>()
                .Property(e => e.Ec)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsBranch>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsBranch>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsBranch>()
                .HasMany(e => e.ClientMerchantsTerminals)
                .WithRequired(e => e.ClientMerchantsBranch)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantsCashBack>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCashBack>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCashBack>()
                .Property(e => e.Percentage)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsCashBack>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCurrentAccount>()
                .Property(e => e.Bank)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCurrentAccount>()
                .Property(e => e.Agency)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCurrentAccount>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsCurrentAccount>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsFirstTransaction>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsHotDeals>()
                .Property(e => e.PercentageBeblue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsHotDeals>()
                .Property(e => e.PercentageEstablishiment)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsHotDeals>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsHotDeals>()
                .Property(e => e.PercentageProvider)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.Browser)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.Location)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSignContracts>()
                .Property(e => e.IpAddress)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsPartners>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSplitReceivers>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantSplitRules>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSplitRules>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantSplitRules>()
                .Property(e => e.MaxAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsProducts>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsProducts>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsProducts>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsProducts>()
                .HasMany(e => e.ClientMerchantsProductTaxes)
                .WithRequired(e => e.ClientMerchantsProducts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantsProductTaxes>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsProductTaxes>()
                .Property(e => e.Percentage)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.Modality)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.OptionVisa)
                .HasPrecision(4, 2);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.OptionMaster)
                .HasPrecision(4, 2);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.OptionElo)
                .HasPrecision(4, 2);

            modelBuilder.Entity<ClientMerchantsRatesMdr>()
                .Property(e => e.OptionHipercard)
                .HasPrecision(4, 2);

            modelBuilder.Entity<ClientMerchantsRatingValues>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsRatingValues>()
                .Property(e => e.RatingAverage)
                .HasPrecision(7, 5);

            modelBuilder.Entity<ClientMerchantsRental>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellerCommission>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellerCommission>()
                .Property(e => e.CommissionAmount)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ClientMerchantsSellers>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellers>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellers>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellers>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellersBlacklist>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsSellersWhitelist>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTags>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantStatuses>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantStatuses>()
                .HasMany(e => e.Ap25)
                .WithRequired(e => e.ClientMerchantStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantStatuses>()
                .HasMany(e => e.ClientMerchants)
                .WithRequired(e => e.ClientMerchantStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ClientMerchantsTerminals>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTerminals>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.Amount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.TransactionId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.AutorizeCodeId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.TaxAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.ServiceAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ClientMerchantsTransaction>()
                .Property(e => e.OperationCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.MerchantSubKey)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Currency)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.PaymentCode)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.CardHolder)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.ExpirantionDate)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Bin)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Last4)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.FinancialInstitution)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Serial)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsTransactions>()
                .Property(e => e.Autorization_code)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsUser>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsUser>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsUser>()
                .Property(e => e.Access)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantsUser>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantWorkingHours>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantWorkingHours>()
                .Property(e => e.Day)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantWorkingHours>()
                .Property(e => e.OpeningTime)
                .IsUnicode(false);

            modelBuilder.Entity<ClientMerchantWorkingHours>()
                .Property(e => e.ClosingTime)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.Nsu)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.Amount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.Acquirer)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.CaptureMethod)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.PaymentMethod)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.TransactionId)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.SerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CloudWalkCalback>()
                .Property(e => e.LogicalNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CloVisa>()
                .Property(e => e.TransactionJson)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.DivisionCode)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.Section)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.Group)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.CnaeCode)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.Denomination)
                .IsUnicode(false);

            modelBuilder.Entity<Cnaes>()
                .Property(e => e.MccCode)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationFile>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationFile>()
                .Property(e => e.StoneCode)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationLog>()
                .Property(e => e.PaymentId)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationLog>()
                .Property(e => e.Payload)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationStatus>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<ConciliationStatus>()
                .HasMany(e => e.Ap10)
                .WithRequired(e => e.ConciliationStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ConciliationStatus>()
                .HasMany(e => e.Ap10B)
                .WithRequired(e => e.ConciliationStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ConciliationStatus>()
                .HasMany(e => e.Ap25)
                .WithRequired(e => e.ConciliationStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CostCenter>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CostCenter>()
                .Property(e => e.Charging)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CostCenter>()
                .Property(e => e.Fee)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CostCenter>()
                .Property(e => e.Profit)
                .HasPrecision(14, 9);

            modelBuilder.Entity<CostCenter>()
                .HasMany(e => e.MdrComposition)
                .WithRequired(e => e.CostCenter)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CostCenter>()
                .HasMany(e => e.RentalMdrComposition)
                .WithRequired(e => e.CostCenter)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Currency>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<Currency>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Currency>()
                .Property(e => e.Symbol)
                .IsUnicode(false);

            modelBuilder.Entity<Currency>()
                .Property(e => e.Icon)
                .IsUnicode(false);

            modelBuilder.Entity<Currency>()
                .HasMany(e => e.CashBackAccount)
                .WithRequired(e => e.Currency)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomerInvitationMethodRegister>()
                .Property(e => e.InvitationMethod)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerPreferences>()
                .Property(e => e.PreferenceTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerPreferences>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerPreferenceType>()
                .Property(e => e.CustomerPreferenceTypeId)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerPreferenceType>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.Street)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.Details)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequests>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequestStatus>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequestStatus>()
                .HasMany(e => e.CustomerRequests)
                .WithRequired(e => e.CustomerRequestStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomerRequestTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerRequestTypes>()
                .HasMany(e => e.CustomerRequests)
                .WithRequired(e => e.CustomerRequestTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.Pin)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.CurrentDevice)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.Platform)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.NewPhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.DashboardJson)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.CurrentCity)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.ResetToken)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.Secrect)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.RefreshToken)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.ResetedPass)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .Property(e => e.FacebookNewId)
                .IsUnicode(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CashbackInviteLinkCustomers)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CashbackSurveySent)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CashbackVoucherCustomer)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CustomerInvitationMethodRegister)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.CustomerPreferences)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.DashboardAccess)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.MarketPlaceAccountTransaction)
                .WithOptional(e => e.Customers)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Customers>()
                .HasMany(e => e.PhoneRegister)
                .WithRequired(e => e.Customers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomersMerchantsFavorites>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<CustumersComments>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<CustumersComments>()
                .Property(e => e.CustumersCommentsComment)
                .IsUnicode(false);

            modelBuilder.Entity<CustumersComments>()
                .Property(e => e.CustumersCommentedId)
                .IsUnicode(false);

            modelBuilder.Entity<DashboardAccess>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<DashboardAccess>()
                .Property(e => e.Salt)
                .IsUnicode(false);

            modelBuilder.Entity<DateClosingErrorLog>()
                .Property(e => e.Messageria)
                .IsUnicode(false);

            modelBuilder.Entity<DateClosingErrorLog>()
                .Property(e => e.InnerMessage)
                .IsUnicode(false);

            modelBuilder.Entity<Department>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<EstablishmenTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<EstablishmenTypes>()
                .HasMany(e => e.Merchants)
                .WithOptional(e => e.EstablishmenTypes)
                .WillCascadeOnDelete();

            modelBuilder.Entity<ExtraDataPreset>()
                .Property(e => e.Key)
                .IsUnicode(false);

            modelBuilder.Entity<Flags>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Flags>()
                .Property(e => e.FlagCode)
                .IsUnicode(false);

            modelBuilder.Entity<Flags>()
                .Property(e => e.Icon)
                .IsUnicode(false);

            modelBuilder.Entity<GatewayStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<GatewayStatus>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<GatewayStatus>()
                .Property(e => e.PaymentGatewayCode)
                .IsUnicode(false);

            modelBuilder.Entity<GatewayStatus>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<GatewayStatus>()
                .HasMany(e => e.PaymentGatewayTransaction)
                .WithRequired(e => e.GatewayStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Installations>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Installations>()
                .Property(e => e.TrackUri)
                .IsUnicode(false);

            modelBuilder.Entity<Installations>()
                .Property(e => e.TrackNumber)
                .IsUnicode(false);

            modelBuilder.Entity<LogicalNumber>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.EndpointOrigin)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.Payload)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.DeviceOS)
                .IsUnicode(false);

            modelBuilder.Entity<LoginRegisterLogs>()
                .Property(e => e.AppVersion)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccount>()
                .Property(e => e.WaitingFunds)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MarketPlaceAccount>()
                .Property(e => e.Available)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MarketPlaceAccount>()
                .Property(e => e.Transferred)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MarketPlaceAccount>()
                .HasMany(e => e.MarketPlaceBulkAnticipations)
                .WithRequired(e => e.MarketPlaceAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccount>()
                .HasMany(e => e.MarketPlaceAccountTransaction)
                .WithRequired(e => e.MarketPlaceAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.TransactionCode)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.DebitAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.CreditAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.AccountBalance)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.PaymentReference)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.GrossValue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.LiquidValue)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.SellerId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.CashbackId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.Mdr)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.PayAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.SellerCommission)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.PaymentStatus)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.InstalmentsCashback)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.InstalmentsAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.TypeSale)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.SerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .Property(e => e.PaymentId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .HasMany(e => e.MarketPlaceAccountTransactionPaymentTransactions)
                .WithRequired(e => e.MarketPlaceAccountTransaction)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccountTransaction>()
                .HasMany(e => e.MarketPlaceBulkAnticipationsTransactions)
                .WithRequired(e => e.MarketPlaceAccountTransaction)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPayment>()
                .Property(e => e.NameFile)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPayment>()
                .Property(e => e.Amount)
                .HasPrecision(20, 11);

            modelBuilder.Entity<MarketPlaceAccountTransactionPayment>()
                .HasMany(e => e.MarketPlaceAccountTransactionPaymentMerchant)
                .WithRequired(e => e.MarketPlaceAccountTransactionPayment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPayment>()
                .HasMany(e => e.MarketPlaceAccountTransactionPaymentTransactions)
                .WithRequired(e => e.MarketPlaceAccountTransactionPayment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentMerchant>()
                .Property(e => e.LiquidValue)
                .HasPrecision(20, 11);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentMerchant>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentMerchant>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentMerchant>()
                .Property(e => e.LoteNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentTransactions>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentTransactions>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentTransactions_bk>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceAccountTransactionPaymentTransactions_bk>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .Property(e => e.RequestedAmount)
                .HasPrecision(30, 16);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .Property(e => e.Timeframe)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .Property(e => e.Fee)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceBulkAnticipations>()
                .HasMany(e => e.MarketPlaceBulkAnticipationsTransactions)
                .WithRequired(e => e.MarketPlaceBulkAnticipations)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MarketPlaceBulkAnticipationsTransactions>()
                .Property(e => e.BuckAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MarketPlaceTransactionType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MarketPlaceTransactionType>()
                .HasMany(e => e.MarketPlaceAccountTransaction)
                .WithRequired(e => e.MarketPlaceTransactionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<Mcc>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.AcquirerCodeMcc)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.BoletoMdr)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.ClientMerchantOnboardingCaptureMethods)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.ClientMerchantOnboardings)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.MdrOnboarding)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mcc>()
                .HasMany(e => e.Mdr)
                .WithRequired(e => e.Mcc)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.Charging)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.Fee)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.Profit)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.ProfitPercentage)
                .HasPrecision(14, 2);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Mdr>()
                .Property(e => e.AdmRate)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Mdr>()
                .HasMany(e => e.MdrComposition)
                .WithRequired(e => e.Mdr)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Mdr>()
                .HasMany(e => e.MdrNegotiation)
                .WithRequired(e => e.Mdr)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MdrComposition>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MdrComposition>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.Rate)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.Discount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.FlatRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.MinimumDiscountAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.AntecipationDiscount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.AdmDiscount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.AdmFlatRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MdrNegotiation>()
                .Property(e => e.AntecipationFlatRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MdrOnboarding>()
                .Property(e => e.Rate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<MdrRepresentative>()
                .Property(e => e.Rate)
                .HasPrecision(20, 10);

            modelBuilder.Entity<MdrRepresentative>()
                .Property(e => e.FlatRate)
                .HasPrecision(20, 10);

            modelBuilder.Entity<MdrRepresentative>()
                .Property(e => e.Discount)
                .HasPrecision(20, 10);

            modelBuilder.Entity<MdrType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantAccount>()
                .Property(e => e.WaitingFunds)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantAccount>()
                .Property(e => e.Available)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantAccount>()
                .Property(e => e.Transferred)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantAccount>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantBalance)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantBalanceBlocked)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantBalanceFuture)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantBalanceItem)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantBalanceOperation)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantAccount>()
                .HasMany(e => e.MerchantPayment)
                .WithRequired(e => e.MerchantAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.BalanceAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.BalanceOldAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.Amount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.Fee)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.NetAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalance>()
                .Property(e => e.RealNetAmount)
                .HasPrecision(20, 6);

            modelBuilder.Entity<MerchantBalance>()
                .HasMany(e => e.MerchantBalanceItem)
                .WithRequired(e => e.MerchantBalance)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantBalanceBlocked>()
                .Property(e => e.BlockedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MerchantBalanceBlocked>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MerchantBalanceFuture>()
                .Property(e => e.Amount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceFuture>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalanceFuture>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.BalanceAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.BalanceOldAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.Amount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.Fee)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.AnticipationFee)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.NetAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.LotNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .Property(e => e.Spread)
                .HasPrecision(18, 9);

            modelBuilder.Entity<MerchantBalanceOperation>()
                .HasMany(e => e.MerchantBalanceOperation1)
                .WithOptional(e => e.MerchantBalanceOperation2)
                .HasForeignKey(e => e.PaymentBalanceOperationId);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.AccountNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.AccountVerificationCode)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.BankBranchCode)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.BranchVerificationCode)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.LegalTaxName)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .HasMany(e => e.ClientMerchantAlias)
                .WithRequired(e => e.MerchantBankAccount)
                .HasForeignKey(e => e.MerchantAccountId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.MerchantBankAccount)
                .HasForeignKey(e => e.MerchantBankAccountId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantBankAccount>()
                .HasMany(e => e.MerchantPaymentOperation)
                .WithRequired(e => e.MerchantBankAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.AffiliationKey)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.Mid)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.AutomaticAntecipationRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.GuaranteeRate)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.MinimumTariffAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .Property(e => e.ShopIdString)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.AppsCaptureType)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.CaptureMethodTerminals)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.Installations)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.MdrNegotiation)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.MerchantCaptureMethodAntecipation)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.RentalConfiguration)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethod>()
                .HasMany(e => e.SaleBoleto)
                .WithRequired(e => e.MerchantCaptureMethod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantCaptureMethodAntecipation>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantCaptureMethodAntecipation>()
                .Property(e => e.AutomaticAntecipationRate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantCaptureMethodAntecipation>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCaptureMethodAntecipation>()
                .Property(e => e.GuaranteeRate)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MerchantCoverImages>()
                .Property(e => e.id)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCoverImages>()
                .Property(e => e.uri)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantCoverImages>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantDocument>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantDocument>()
                .Property(e => e.DocumentName)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantDocument>()
                .Property(e => e.TypeDocument)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantDocument>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantDocument>()
                .Property(e => e.DocumentUrl)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantExtraData>()
                .Property(e => e.Key)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantExtraData>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantExtraData>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantFile>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantFile>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantGroups>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantGroups>()
                .HasMany(e => e.ClientMerchantGroups)
                .WithRequired(e => e.MerchantGroups)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.Amount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.LotNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.ReturnMessage)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.SendBy)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.IdOnBankFile)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.BlockedByUser)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .Property(e => e.UnlockedByUser)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPayment>()
                .HasMany(e => e.MerchantBalanceBlocked)
                .WithRequired(e => e.MerchantPayment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantPaymentFrequency>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentFrequency>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentFrequency>()
                .Property(e => e.Cron)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.Amount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.NetAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.SourceBankId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.LotNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentOperation>()
                .Property(e => e.Situation)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentPeriod>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentPeriod>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentPeriod>()
                .HasMany(e => e.MerchantPayment)
                .WithRequired(e => e.MerchantPaymentPeriod)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantPaymentStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentStatus>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantPaymentStatus>()
                .HasMany(e => e.MerchantPayment)
                .WithRequired(e => e.MerchantPaymentStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantPaymentType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.AddrLine1)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.AddrLine2)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.Category)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.PaymentMethods)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .Property(e => e.OBS)
                .IsUnicode(false);

            modelBuilder.Entity<Merchants>()
                .HasMany(e => e.CashbackAccountTransactionProducts)
                .WithRequired(e => e.Merchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Merchants>()
                .HasMany(e => e.CashbackAnswer)
                .WithRequired(e => e.Merchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Merchants>()
                .HasMany(e => e.CashbackProductMerchant)
                .WithRequired(e => e.Merchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Merchants>()
                .HasMany(e => e.CashbackSurveySent)
                .WithRequired(e => e.Merchants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MerchantsRatings>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MerchantStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrier>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrier>()
                .HasMany(e => e.MobileSimCard)
                .WithRequired(e => e.MobileCarrier)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MobileCarrierApn>()
                .Property(e => e.Uri)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrierApn>()
                .Property(e => e.User)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrierApn>()
                .Property(e => e.Pass)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrierApn>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MobileCarrierApn>()
                .HasMany(e => e.MobileSimCard)
                .WithRequired(e => e.MobileCarrierApn)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MobileSimCard>()
                .Property(e => e.SerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<MobileSimCard>()
                .Property(e => e.Owner)
                .IsUnicode(false);

            modelBuilder.Entity<MobileSimCard>()
                .HasMany(e => e.MobileSimCardHistorical)
                .WithRequired(e => e.MobileSimCard)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MobileSimCardHistorical>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<MobileStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MonitoramentoContatos>()
                .Property(e => e.Contato)
                .IsUnicode(false);

            modelBuilder.Entity<MonitoramentoContatos>()
                .Property(e => e.Nome)
                .IsUnicode(false);

            modelBuilder.Entity<MovementType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<MovementType>()
                .Property(e => e.Nature)
                .IsUnicode(false);

            modelBuilder.Entity<MovementType>()
                .Property(e => e.Operator)
                .IsUnicode(false);

            modelBuilder.Entity<MovementType>()
                .HasMany(e => e.MerchantBalance)
                .WithRequired(e => e.MovementType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.PrimaryEmail)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.FirstName)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.LastName)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.DisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Company)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.BirthDateRaw)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Address2)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Culture)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.FullName)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Gender)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Language)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.MailAddress)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Nickname)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.TimeZone)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Salt)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.PasswordHash)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.DigestHa1Hash)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Roles)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Permissions)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.RecoveryToken)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.RefIdStr)
                .IsUnicode(false);

            modelBuilder.Entity<NewParentAuth>()
                .Property(e => e.Meta)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardAction>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardAction>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardAction>()
                .HasMany(e => e.OnBoardActionTarget)
                .WithRequired(e => e.OnBoardAction)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardAction>()
                .HasMany(e => e.OnboardRequestAction)
                .WithRequired(e => e.OnBoardAction)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardAction>()
                .HasMany(e => e.OnBoardTransition)
                .WithMany(e => e.OnBoardAction)
                .Map(m => m.ToTable("OnBoardTransitionAction").MapLeftKey("OnBoardActionId").MapRightKey("OnBoardTransitionId"));

            modelBuilder.Entity<OnBoardActionType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardActionType>()
                .HasMany(e => e.OnBoardAction)
                .WithRequired(e => e.OnBoardActionType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardActivity>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardActivity>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardActivity>()
                .HasMany(e => e.OnBoardActivityTarget)
                .WithRequired(e => e.OnBoardActivity)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardActivity>()
                .HasMany(e => e.OnBoardTransitionActivity)
                .WithRequired(e => e.OnBoardActivity)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardActivity>()
                .HasMany(e => e.OnBoardState)
                .WithMany(e => e.OnBoardActivity)
                .Map(m => m.ToTable("OnBoardStateActivity").MapLeftKey("OnBoardActivityId").MapRightKey("OnBoardStateId"));

            modelBuilder.Entity<OnBoardActivityType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardActivityType>()
                .HasMany(e => e.OnBoardActivity)
                .WithRequired(e => e.OnBoardActivityType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardGroup>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardGroup>()
                .HasMany(e => e.OnBoardActionTarget)
                .WithRequired(e => e.OnboardGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardGroup>()
                .HasMany(e => e.OnBoardActivityTarget)
                .WithRequired(e => e.OnboardGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardGroup>()
                .HasMany(e => e.OnboardUser)
                .WithMany(e => e.OnboardGroup)
                .Map(m => m.ToTable("OnboardGroupMember").MapLeftKey("OnboardGroupId").MapRightKey("OnboardProcessUserId"));

            modelBuilder.Entity<OnboardProcess>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnBoardAction)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnBoardActivity)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnboardGroup)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnboardRequest)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnBoardState)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnBoardTransition)
                .WithRequired(e => e.OnboardProcess)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardProcess>()
                .HasMany(e => e.OnboardUser)
                .WithMany(e => e.OnboardProcess)
                .Map(m => m.ToTable("OnboardProcessAdmin").MapLeftKey("OnboardProcessId").MapRightKey("OnboardProcessUserId"));

            modelBuilder.Entity<OnboardRequest>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequest>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequest>()
                .HasMany(e => e.OnboardRequestAction)
                .WithRequired(e => e.OnboardRequest)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardRequest>()
                .HasMany(e => e.OnboardRequestData)
                .WithRequired(e => e.OnboardRequest)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardRequest>()
                .HasMany(e => e.OnboardRequestFile)
                .WithRequired(e => e.OnboardRequest)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardRequest>()
                .HasMany(e => e.OnboardRequestNote)
                .WithRequired(e => e.OnboardRequest)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardRequest>()
                .HasMany(e => e.OnboardUser1)
                .WithMany(e => e.OnboardRequest1)
                .Map(m => m.ToTable("OnboardRequestStakeHolder").MapLeftKey("OnboardRequestId").MapRightKey("OnboardProcessUserId"));

            modelBuilder.Entity<OnboardRequestData>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequestData>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequestFile>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequestFile>()
                .Property(e => e.MIMEType)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardRequestNote>()
                .Property(e => e.Note)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardState>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardState>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardState>()
                .HasMany(e => e.OnboardRequest)
                .WithRequired(e => e.OnBoardState)
                .HasForeignKey(e => e.CurrentStateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardState>()
                .HasMany(e => e.OnBoardTransition)
                .WithRequired(e => e.OnBoardState)
                .HasForeignKey(e => e.CurrentStateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardState>()
                .HasMany(e => e.OnBoardTransition1)
                .WithRequired(e => e.OnBoardState1)
                .HasForeignKey(e => e.NextStateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardStateTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnBoardStateTypes>()
                .HasMany(e => e.OnBoardState)
                .WithRequired(e => e.OnBoardStateTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardTarget>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardTarget>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardTarget>()
                .HasMany(e => e.OnBoardActionTarget)
                .WithRequired(e => e.OnboardTarget)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardTarget>()
                .HasMany(e => e.OnBoardActivityTarget)
                .WithRequired(e => e.OnboardTarget)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardTransition>()
                .HasMany(e => e.OnboardRequestAction)
                .WithRequired(e => e.OnBoardTransition)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnBoardTransitionActivity>()
                .HasMany(e => e.OnBoardTransition)
                .WithRequired(e => e.OnBoardTransitionActivity)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardUser>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<OnboardUser>()
                .HasMany(e => e.OnboardRequest)
                .WithRequired(e => e.OnboardUser)
                .HasForeignKey(e => e.OnboardProcessUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardUser>()
                .HasMany(e => e.OnboardRequestFile)
                .WithRequired(e => e.OnboardUser)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OnboardUser>()
                .HasMany(e => e.OnboardRequestNote)
                .WithRequired(e => e.OnboardUser)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PaymentGateway>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGateway>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGateway>()
                .HasMany(e => e.GatewayStatus)
                .WithRequired(e => e.PaymentGateway)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PaymentGateway>()
                .HasMany(e => e.PaymentGatewayTransaction)
                .WithRequired(e => e.PaymentGateway)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Nsu)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.AcquirerNsu)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Value)
                .HasPrecision(14, 2);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.ResponseCode)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.AuthorizationNumber)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Terminal)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.TerminalSerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Acquirer)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.HostResponse)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.CaptureMode)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.EstablishmentCode)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Mid)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.InfoTransaction)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.Product)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.AquirerLogical)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentGatewayTransaction>()
                .Property(e => e.AcquirerCode)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentLog>()
                .Property(e => e.PaymentId)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentLog>()
                .Property(e => e.Payload)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentLog>()
                .Property(e => e.PaymentStatus)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentLog>()
                .Property(e => e.StackTrace)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentLog>()
                .Property(e => e.PaymentReference)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentOperation>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentOperation>()
                .Property(e => e.SendFileBlobUri)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentOperation>()
                .Property(e => e.ReturnFileBlobUri)
                .IsUnicode(false);

            modelBuilder.Entity<PaymentOperation>()
                .HasMany(e => e.MerchantPaymentOperation)
                .WithRequired(e => e.PaymentOperation)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.ALUGUEL)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.INSTALAÇÃO)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.R____30_transações)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.R_____30_transações)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.C__30_transações)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.C__30_transações1)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Plan1_>()
                .Property(e => e.DOC)
                .HasPrecision(19, 4);

            modelBuilder.Entity<PlataformType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<PlataformType>()
                .HasMany(e => e.ClientMerchantOnboardingCaptureMethods)
                .WithRequired(e => e.PlataformType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PlataformType>()
                .HasMany(e => e.MerchantCaptureMethod)
                .WithRequired(e => e.PlataformType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<presage_tran>()
                .Property(e => e.nsu)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.AppDescription)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.POSDescription)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.ProductDescription)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.Category)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.Thumbnail)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .Property(e => e.ProductSKU)
                .IsUnicode(false);

            modelBuilder.Entity<Product>()
                .HasMany(e => e.CashbackAccountTransactionProducts)
                .WithRequired(e => e.Product)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasMany(e => e.CashbackProductMerchant)
                .WithRequired(e => e.Product)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductList>()
                .Property(e => e.ListName)
                .IsUnicode(false);

            modelBuilder.Entity<ProductList>()
                .Property(e => e.ListTag)
                .IsUnicode(false);

            modelBuilder.Entity<RatePlanTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<RatePlanTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RatePlanTypes>()
                .HasMany(e => e.MerchantCaptureMethod)
                .WithRequired(e => e.RatePlanTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Rental>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Rental>()
                .Property(e => e.RentAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentalConfiguration>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<RentalConfiguration>()
                .Property(e => e.Discount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalConfiguration>()
                .Property(e => e.ChargeAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalConfiguration>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<RentalMdr>()
                .Property(e => e.Charging)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalMdr>()
                .Property(e => e.Fee)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalMdr>()
                .Property(e => e.Profit)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalMdr>()
                .Property(e => e.ProfitPercentage)
                .HasPrecision(14, 2);

            modelBuilder.Entity<RentalMdr>()
                .HasMany(e => e.RentalConfiguration)
                .WithRequired(e => e.RentalMdr)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RentalMdrComposition>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RentalMdrComposition>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<RentalPeriod>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<RentalRange>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<RentalRange>()
                .Property(e => e.MinimumVolumeAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentalRange>()
                .Property(e => e.MaximumVolumeAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentalRange>()
                .Property(e => e.RentAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentalType>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<RentEstablishments>()
                .Property(e => e.MaxVolume)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentEstablishments>()
                .Property(e => e.MinVolume)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentEstablishments>()
                .Property(e => e.Discount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<RentEstablishments>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<RentEstablishments>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFiles>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFiles>()
                .Property(e => e.FileUrl)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFiles>()
                .Property(e => e.Nsu)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFiles>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFiles>()
                .HasMany(e => e.RtmFilePayments)
                .WithRequired(e => e.RtmFiles)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmFiles>()
                .HasMany(e => e.RtmPaymentErrors)
                .WithRequired(e => e.RtmFiles)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmFileTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFileTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFileTypes>()
                .Property(e => e.SubCode)
                .IsUnicode(false);

            modelBuilder.Entity<RtmFileTypes>()
                .HasMany(e => e.RtmFiles)
                .WithRequired(e => e.RtmFileTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmFileTypes>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.RtmFileTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmMovementTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RtmMovementTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmMovementTypes>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.RtmMovementTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmPaymentErrors>()
                .Property(e => e.Field)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPaymentErrors>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPaymentErrors>()
                .Property(e => e.Message)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.MerchantName)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.MerchantTaxId)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.IspbLiquidationBank)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.IspbMerchantBank)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<RtmPayments>()
                .Property(e => e.PaymentAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RtmPayments>()
                .HasMany(e => e.RtmFilePayments)
                .WithRequired(e => e.RtmPayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmPayments>()
                .HasMany(e => e.RtmPaymentErrors)
                .WithRequired(e => e.RtmPayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmPayments>()
                .HasMany(e => e.RtmPaymentInstallments)
                .WithRequired(e => e.RtmPayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmPayments>()
                .HasMany(e => e.RtmPaymentStatusHistories)
                .WithRequired(e => e.RtmPayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmPointOfSaleTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPointOfSaleTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmPointOfSaleTypes>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.RtmPointOfSaleTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RtmStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmStatuses>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<RtmStatuses>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.RtmStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmStatuses>()
                .HasMany(e => e.RtmPaymentStatusHistories)
                .WithRequired(e => e.RtmStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RtmTransferForms>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<RtmTransferForms>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<RtmTransferForms>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.RtmTransferForms)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.Amount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.Fee)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.Spread)
                .HasPrecision(25, 15);

            modelBuilder.Entity<Sale>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CaptureMode)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.Metadata)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<Sale>()
                .Property(e => e.TradeRepresentativeGroupAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<Sale>()
                .Property(e => e.TradeGroupAmountComission)
                .HasPrecision(14, 2);

            modelBuilder.Entity<Sale>()
                .Property(e => e.TradeGroupAntecipatedComission)
                .HasPrecision(19, 2);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CodigoDoPedido)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.NsuHostBandeira)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .Property(e => e.CustomerFee)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Sale>()
                .Property(e => e.NsuWithoutLeftZeros)
                .IsUnicode(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.MerchantBalanceItem)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.RtmPaymentInstallments)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.SaleInstallment)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.SaleMetadata)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale>()
                .HasMany(e => e.TransactionsConciliationLog)
                .WithRequired(e => e.Sale)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.NetAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.Fee)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.Spread)
                .HasPrecision(14, 9);

            modelBuilder.Entity<Sale_bk>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.NetAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.Fee)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.Spread)
                .HasPrecision(14, 9);

            modelBuilder.Entity<sale_teste>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.Amount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.Fee)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.AntecipationFee)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.SerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.Mid)
                .IsUnicode(false);

            modelBuilder.Entity<SaleAcquirer>()
                .Property(e => e.CaptureMethod)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.Barcode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.Amount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.NetAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.MdrAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleBoleto>()
                .Property(e => e.Payer)
                .IsUnicode(false);

            modelBuilder.Entity<SaleClosing>()
                .Property(e => e.MerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleClosing>()
                .Property(e => e.MovementAmount)
                .HasPrecision(18, 9);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.GrossAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.nsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.TradeGroupAmountComission)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.SubacquirerSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.RepresentativeSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.SubacquirerAntecipation)
                .HasPrecision(10, 2);

            modelBuilder.Entity<SaleInstallment>()
                .Property(e => e.RepresentativeAntecipation)
                .HasPrecision(10, 2);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.CercUrInstallments)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.MerchantBalanceItem)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.RtmPaymentInstallments)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.SaleInstallmentSplits)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.UrPagamentoChargeback)
                .WithRequired(e => e.SaleInstallment)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment>()
                .HasMany(e => e.UrParcelas)
                .WithRequired(e => e.SaleInstallment)
                .HasForeignKey(e => e.IdParcela)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleInstallment_bk>()
                .Property(e => e.GrossAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallment_bk>()
                .Property(e => e.NetAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallment_bk>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallment_bk>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallment_bk>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.GrossAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.NetAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.nsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleInstallmentSplits>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleMetadata>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<SaleMetadata>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<SaleMetadata>()
                .Property(e => e.CompanyId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleOrigem>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.Amount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.Fee)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.Spread)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.CaptureMode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.Metadata)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.TradeRepresentativeGroupAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.TradeGroupAmountComission)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleRefused>()
                .Property(e => e.TradeGroupAntecipatedComission)
                .HasPrecision(19, 2);

            modelBuilder.Entity<SaleRefused>()
                .HasMany(e => e.SaleRefusedInstallment)
                .WithRequired(e => e.SaleRefused)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.GrossAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.Nsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleRefusedInstallment>()
                .Property(e => e.TradeGroupAmountComission)
                .HasPrecision(14, 2);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.MasterId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.ParticipantId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.Amount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.NetAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AdmAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.PercentageSplitApplied)
                .HasPrecision(5, 2);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.PercentageMdrApplied)
                .HasPrecision(5, 2);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.Fee)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.Spread)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.CaptureMode)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.Metadata)
                .IsUnicode(false);

            modelBuilder.Entity<SaleSplits>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<SaleSplits>()
                .HasMany(e => e.SaleInstallmentSplits)
                .WithRequired(e => e.SaleSplits)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<SaleStatus>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SaleStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.Sale)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleBoleto)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleInstallment)
                .WithOptional(e => e.SaleStatus)
                .HasForeignKey(e => e.SaleStatusId);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleInstallment1)
                .WithOptional(e => e.SaleStatus1)
                .HasForeignKey(e => e.TradeGroupStatusId);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleInstallmentSplits)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleStatusHistorical)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleWithoutEC)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatus>()
                .HasMany(e => e.SaleWithoutECInstallment)
                .WithRequired(e => e.SaleStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleStatusHistorical>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<SaleType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<SaleType>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SaleType>()
                .HasMany(e => e.RtmPayments)
                .WithRequired(e => e.SaleType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleType>()
                .HasMany(e => e.Sale)
                .WithRequired(e => e.SaleType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleType>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.SaleType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleType>()
                .HasMany(e => e.SaleWithoutEC)
                .WithRequired(e => e.SaleType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleWithoutEC>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<SaleWithoutEC>()
                .Property(e => e.Amount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SaleWithoutEC>()
                .Property(e => e.NetAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SaleWithoutEC>()
                .Property(e => e.TerminalSerial)
                .IsUnicode(false);

            modelBuilder.Entity<SaleWithoutEC>()
                .HasMany(e => e.SaleWithoutECInstallment)
                .WithRequired(e => e.SaleWithoutEC)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SaleWithoutECInstallment>()
                .Property(e => e.GrossAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SaleWithoutECInstallment>()
                .Property(e => e.NetAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SaleWithoutECInstallment>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SaleWithoutECInstallment>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ScheduleCommand>()
                .Property(e => e.Command)
                .IsUnicode(false);

            modelBuilder.Entity<ScheduleCommand>()
                .Property(e => e.CommandKey)
                .IsUnicode(false);

            modelBuilder.Entity<ScheduleCommand>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<ScheduleCommand>()
                .Property(e => e.SuccessMessage)
                .IsUnicode(false);

            modelBuilder.Entity<ScheduleCommand>()
                .Property(e => e.SlackPayload)
                .IsUnicode(false);

            modelBuilder.Entity<SplitTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<SplitTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SplitTypes>()
                .HasMany(e => e.SaleSplits)
                .WithRequired(e => e.SplitTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Square>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Stock>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.StoneCode)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Atk)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Itk)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.TransactionType)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Amount)
                .HasPrecision(13, 4);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.TransactionStatus)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.StatusDescription)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.FantasyName)
                .IsUnicode(false);

            modelBuilder.Entity<StoneTransactions>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<SubAcquirersAccount>()
                .Property(e => e.WaitingFunds)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SubAcquirersAccount>()
                .Property(e => e.Available)
                .HasPrecision(14, 9);

            modelBuilder.Entity<SubAcquirersAccount>()
                .Property(e => e.Transferred)
                .HasPrecision(14, 9);

            modelBuilder.Entity<TeaserCity>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<TeaserCity>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<TeaserCity>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<TeaserCityCustomer>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<TeaserCityCustomer>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.SerialNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.PlataformId)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.OBS)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.Charger)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.Version)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.Lid)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .Property(e => e.NumeroDeNotaFiscal)
                .IsUnicode(false);

            modelBuilder.Entity<Terminal>()
                .HasMany(e => e.CaptureMethodTerminals)
                .WithRequired(e => e.Terminal)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Terminal>()
                .HasMany(e => e.Installations)
                .WithRequired(e => e.Terminal)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Terminal>()
                .HasMany(e => e.TerminalHistorical)
                .WithRequired(e => e.Terminal)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TerminalHistorical>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalManufacturer>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalManufacturer>()
                .HasMany(e => e.TerminalModel)
                .WithRequired(e => e.TerminalManufacturer)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TerminalModel>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalModel>()
                .HasMany(e => e.Rental)
                .WithRequired(e => e.TerminalModel)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TerminalModel>()
                .HasMany(e => e.RentalMdr)
                .WithRequired(e => e.TerminalModel)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TerminalModel>()
                .HasMany(e => e.Terminal)
                .WithRequired(e => e.TerminalModel)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TerminalPlataform>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalPlataform>()
                .Property(e => e.code)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TerminalType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Timezone>()
                .HasMany(e => e.TimezoneAdjustmentRule)
                .WithOptional(e => e.Timezone)
                .WillCascadeOnDelete();

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.RG)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Gender)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.ZipCode)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Neighborhood)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Street)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Complement)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Password)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.SaltPassword)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.AllowedColumns)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.CellPhone)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .Property(e => e.DaysOfPayment)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.ClientMerchantOnboardings)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeTokens)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeRates)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativePayments)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeBalances)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeAccounts)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeLogs)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeLoginHistories)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentative>()
                .HasMany(e => e.TradeRepresentativeClients)
                .WithRequired(e => e.TradeRepresentative)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeAccounts>()
                .Property(e => e.Available)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeApiKey>()
                .Property(e => e.Api_key)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeApiKey>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.GrossAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.NetAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.SubacquirerSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.SubacquirerAntecipatedSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.SubacquirerMdrSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.RepresentativeSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.RepresentativeAntecipatedSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalanceInstallments>()
                .Property(e => e.RepresentativeMdrSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.OldBalance)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.NewBalance)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.GrossReleaseAmount)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.ReleaseFee)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.NetReleaseAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .Property(e => e.TotalAmount)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativeBalances>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.TradeRepresentativeBalances)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .Property(e => e.Agency)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .Property(e => e.Account)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .Property(e => e.PixKey)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccounts>()
                .HasMany(e => e.TradeRepresentativePayments)
                .WithRequired(e => e.TradeRepresentativeBankAccounts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeBankAccountTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBankAccountTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBrandRates>()
                .Property(e => e.Rate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeBrandRates>()
                .Property(e => e.FinalRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeBrandRates>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeBrandRates>()
                .Property(e => e.DeletedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeClients>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .Property(e => e.LegalName)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .Property(e => e.TaxId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .Property(e => e.PaymentWalletId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .Property(e => e.LogoUri)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeGroupAccount)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeGroupBalance)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeGroupCallUrls)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeGroupMdr)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeGroupMdrHistorical)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroup>()
                .HasMany(e => e.TradeRepresentativeNotifications)
                .WithRequired(e => e.TradeRepresentativeGroup)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroupAccount>()
                .HasMany(e => e.TradeRepresentativeGroupBalance)
                .WithRequired(e => e.TradeRepresentativeGroupAccount)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.BalanceAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.BalanceOldAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.Amount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.Fee)
                .HasPrecision(20, 9);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.NetAmount)
                .HasPrecision(20, 9);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupBalance>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupCallUrls>()
                .Property(e => e.Id)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupCost>()
                .Property(e => e.Cost)
                .HasPrecision(14, 2);

            modelBuilder.Entity<TradeRepresentativeGroupCost>()
                .Property(e => e.MinimalEcCost)
                .HasPrecision(14, 2);

            modelBuilder.Entity<TradeRepresentativeGroupMdr>()
                .Property(e => e.Rate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<TradeRepresentativeGroupMdrHistorical>()
                .Property(e => e.Rate)
                .HasPrecision(14, 2);

            modelBuilder.Entity<TradeRepresentativeGroupPortal>()
                .Property(e => e.Metadata)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupPortal>()
                .Property(e => e.Dns)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupPortal>()
                .Property(e => e.ProviderDns)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeGroupPortal>()
                .Property(e => e.Style)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeInvoices>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeInvoices>()
                .Property(e => e.Observation)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeInvoiceStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeInvoiceStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLoginHistories>()
                .Property(e => e.RequestIp)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLoginHistories>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.RequestUrl)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.RequestBody)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.RequestMethod)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.ResponseBody)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeLogs>()
                .Property(e => e.RequestIp)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeNotifications>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeNotifications>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeNotifications>()
                .Property(e => e.Action)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeNotifications>()
                .Property(e => e.Source)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.GrossAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.NetAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.AntecipatedAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.SubacquirerSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.SubacquirerAntecipatedSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.SubacquirerMdrSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.RepresentativeSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.RepresentativeAntecipatedSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.RepresentativeMdrSpread)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.RepresentativeAntecipationCost)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePaymentInstallments>()
                .Property(e => e.SubacquirerAntecipationCost)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.BankId)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.PaymentAmount)
                .HasPrecision(15, 2);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.Message)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .Property(e => e.SendedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.TradeRepresentativePayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativePayments>()
                .HasMany(e => e.TradeRepresentativePaymentStatusHistories)
                .WithRequired(e => e.TradeRepresentativePayments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatuses>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatuses>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatuses>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatuses>()
                .HasMany(e => e.TradeRepresentativePayments)
                .WithRequired(e => e.TradeRepresentativePaymentStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatuses>()
                .HasMany(e => e.TradeRepresentativePaymentStatusHistories)
                .WithRequired(e => e.TradeRepresentativePaymentStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatusHistories>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePaymentStatusHistories>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePlanBrandRates>()
                .Property(e => e.Rate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.ProfitRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.AntecipationProfitRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.AntecipationCost)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .Property(e => e.AntecipationCostProfit)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativePlans>()
                .HasMany(e => e.TradeRepresentativePlanBrandRates)
                .WithRequired(e => e.TradeRepresentativePlans)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativePortalApiKeys>()
                .Property(e => e.Source)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.AntecipationRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.ProfitPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.EndedBy)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.AntecipationCost)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .Property(e => e.AntecipationSubCost)
                .HasPrecision(5, 2);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.TradeRepresentativeRates)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .HasMany(e => e.TradeRepresentativeBrandRates)
                .WithRequired(e => e.TradeRepresentativeRates)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRates>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.TradeRepresentativeRates)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRateTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeRateTypes>()
                .HasMany(e => e.ClientMerchants)
                .WithRequired(e => e.TradeRepresentativeRateTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRateTypes>()
                .HasMany(e => e.TradeRepresentativeBalanceInstallments)
                .WithRequired(e => e.TradeRepresentativeRateTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRateTypes>()
                .HasMany(e => e.TradeRepresentativePaymentInstallments)
                .WithRequired(e => e.TradeRepresentativeRateTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeRateTypes>()
                .HasMany(e => e.TradeRepresentativeRates)
                .WithRequired(e => e.TradeRepresentativeRateTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeTokens>()
                .Property(e => e.Token)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeTokens>()
                .Property(e => e.RequestIp)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeTokens>()
                .Property(e => e.RequestIpSuccessful)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeTokenTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeTokenTypes>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<TradeRepresentativeTokenTypes>()
                .HasMany(e => e.TradeRepresentativeTokens)
                .WithRequired(e => e.TradeRepresentativeTokenTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TradeRepresentativeTypes>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TransactionProfile>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.AcquirerCodeTaxes)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.Mdr)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.MdrOnboarding)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.TradeRepresentativeBrandRates)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.TradeRepresentativeGroupMdr)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.TradeRepresentativePlanBrandRates)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TransactionProfile>()
                .HasMany(e => e.TransactionProfileBrand)
                .WithRequired(e => e.TransactionProfile)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TypeSalePaymentPrevision>()
                .Property(e => e.TypeSale)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.DocConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.ISPB)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.DigAgencia)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.Conta)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.DigConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.TipoConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrContasBancarias>()
                .Property(e => e.Valor)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrContasBancarias>()
                .HasMany(e => e.Ap10BLiquidacao)
                .WithRequired(e => e.UrContasBancarias)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UrPagamentoErro>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentoErro>()
                .Property(e => e.ErrorCode)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.StatusUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.CodUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.CodUrCrip)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.DocEc)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.LayoutArquivo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.Valor)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.docSub)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.ValorLiquido)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.ValorAntecipado)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.ValorAdquirente)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.TipoContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.Ispb)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.NumeroConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.DocContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .Property(e => e.MotivoNaoPagamento)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentos>()
                .HasMany(e => e.UrContasBancarias)
                .WithRequired(e => e.UrPagamentos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UrPagamentos>()
                .HasMany(e => e.UrPagamentoErro)
                .WithRequired(e => e.UrPagamentos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UrPagamentos>()
                .HasMany(e => e.UrParcelas)
                .WithRequired(e => e.UrPagamentos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UrPagamentoStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentoStatus>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentoStatus>()
                .Property(e => e.Color)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.PrimaryEmail)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.FirstName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.LastName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.DisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Company)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.BirthDateRaw)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Address2)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Culture)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.FullName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Gender)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Language)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.MailAddress)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Nickname)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.TimeZone)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Salt)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.PasswordHash)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.DigestHa1Hash)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Roles)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Permissions)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.RecoveryToken)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.RefIdStr)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuth>()
                .Property(e => e.Meta)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Provider)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.UserId)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.FullName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.DisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.FirstName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.LastName)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Company)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.PhoneNumber)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.BirthDateRaw)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Address)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Address2)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.City)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.State)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Country)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Culture)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Gender)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Language)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.MailAddress)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Nickname)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.PostalCode)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.TimeZone)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.RefreshToken)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.RequestToken)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.RequestTokenSecret)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Items)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.AccessToken)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.AccessTokenSecret)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.RefIdStr)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthDetails>()
                .Property(e => e.Meta)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRole>()
                .Property(e => e.Role)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRole>()
                .Property(e => e.Permission)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRole>()
                .Property(e => e.RefIdStr)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRole>()
                .Property(e => e.Meta)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRolePermissionGroup>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRolePermissionGroup>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<UserAuthRolePermissionGroup>()
                .Property(e => e.Roles)
                .IsUnicode(false);

            modelBuilder.Entity<ZipCodes>()
                .Property(e => e.ZipCode)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<ZipCodes>()
                .Property(e => e.ST)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<cartao_fraude_elo_um>()
                .Property(e => e.authcode)
                .IsUnicode(false);

            modelBuilder.Entity<cartao_fraude_elo_um>()
                .Property(e => e.cardn)
                .IsUnicode(false);

            modelBuilder.Entity<cbe>()
                .Property(e => e.card)
                .IsUnicode(false);

            modelBuilder.Entity<cbe>()
                .Property(e => e.codauth)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_cielo_22>()
                .Property(e => e.nsu)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_cielo_22>()
                .Property(e => e.codauth)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_elo>()
                .Property(e => e.cd_auth)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_elo>()
                .Property(e => e.numcard)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_master>()
                .Property(e => e.carnumber)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_master>()
                .Property(e => e.authcode)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_master_1>()
                .Property(e => e.carnumber)
                .IsUnicode(false);

            modelBuilder.Entity<fraude_santander>()
                .Property(e => e.valor)
                .HasPrecision(14, 2);

            modelBuilder.Entity<fraude_santander>()
                .Property(e => e.card)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AcquirerAmountSi)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AcquirerAntecipatedAmountSi)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AntecipatedAmountSi)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AuthorizationCodeSi)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CashbackAmountSi)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.GrossAmountSi)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.NetAmountSi)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.nsuSi)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TradeGroupAmountComissionSi)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.StatusUr)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CodUr)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CodUrCrip)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.DocEc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.LayoutArquivo)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Valor)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.docSub)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ValorLiquido)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ValorAntecipado)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ValorAdquirente)
                .HasPrecision(20, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TipoContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Ispb)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.NumeroConta)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.DocContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.MotivoNaoPagamento)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TerminalNsu)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Amount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.StatusReason)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.HolderName)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.LastDigits)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.FirstDigits)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CardExpirationDate)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CardNumber)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AcquirerTransactionKey)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AuthorizedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CapturedAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CashbackAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AcquirerAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ClientMerchantId)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AdmAmount)
                .HasPrecision(14, 9);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.NetAmount)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CustomerId)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.OperationId)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Fee)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Spread)
                .HasPrecision(25, 15);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ConciliationId)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Tid)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CaptureMode)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.Metadata)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AcquirerAntecipatedAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TradeRepresentativeGroupAmount)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TradeGroupAmountComission)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TradeGroupAntecipatedComission)
                .HasPrecision(19, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CodigoDoPedido)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.NsuHostBandeira)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CustomerFee)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.NsuWithoutLeftZeros)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.AgenciaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.CodBancoUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ContaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.DigAgenciaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.DigContaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.DocContaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ISPBUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.TipoContaUc)
                .IsUnicode(false);

            modelBuilder.Entity<ParcelasBackup_20_06_2024>()
                .Property(e => e.ValorUc)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.StatusUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.CodUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.CodUrCrip)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.DocEc)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.LayoutArquivo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.Valor)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.docSub)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.ValorLiquido)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.ValorAntecipado)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.ValorAdquirente)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.TipoContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.Ispb)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.NumeroConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.DocContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk>()
                .Property(e => e.MotivoNaoPagamento)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.StatusUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.CodUr)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.CodUrCrip)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.DocEc)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.Arranjo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.LayoutArquivo)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.Valor)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.docSub)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.ValorLiquido)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.ValorAntecipado)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.ValorAdquirente)
                .HasPrecision(20, 9);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.TipoContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.CodBanco)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.Ispb)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.Agencia)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.NumeroConta)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.DocContaBancaria)
                .IsUnicode(false);

            modelBuilder.Entity<UrPagamentosBk1007>()
                .Property(e => e.MotivoNaoPagamento)
                .IsUnicode(false);
        }
    }
}
