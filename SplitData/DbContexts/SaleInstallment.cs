namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SaleInstallment")]
    public partial class SaleInstallment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SaleInstallment()
        {
            CercUrInstallments = new HashSet<CercUrInstallments>();
            MerchantBalanceItem = new HashSet<MerchantBalanceItem>();
            MerchantBalanceOperationSale = new HashSet<MerchantBalanceOperationSale>();
            RtmPaymentInstallments = new HashSet<RtmPaymentInstallments>();
            SaleInstallmentSplits = new HashSet<SaleInstallmentSplits>();
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
            UrPagamentoChargeback = new HashSet<UrPagamentoChargeback>();
            UrParcelas = new HashSet<UrParcelas>();
            SaleStatusHistorical = new HashSet<SaleStatusHistorical>();
            TransactionsConciliationLog = new HashSet<TransactionsConciliationLog>();
            AntecipationRequest = new HashSet<AntecipationRequest>();
        }

        [Key]
        public int InstallmentId { get; set; }

        public decimal? GrossAmount { get; set; }

        public decimal? NetAmount { get; set; }

        public DateTime? PrevisionPaymentDate { get; set; }

        public int SaleId { get; set; }

        public decimal? AcquirerAmount { get; set; }

        public int? InstalmentNumber { get; set; }

        public int? SaleStatusId { get; set; }

        public decimal? AntecipatedAmount { get; set; }

        public DateTime? AntecipationDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public DateTime? AcquirerPaymentDate { get; set; }

        public decimal? CashbackAmount { get; set; }

        public string AuthorizationCode { get; set; }

        public string nsu { get; set; }

        public DateTime? AcquirerPrevisionDate { get; set; }

        public decimal? AcquirerAntecipatedAmount { get; set; }

        public decimal TradeGroupAmount { get; set; }

        public int? TradeGroupStatusId { get; set; }

        public DateTime? TradeGrpoupPrevisionPaymentDate { get; set; }

        public decimal TradeGroupAntecipatedAmount { get; set; }

        public DateTime? TradeGrpoupPaymentDate { get; set; }

        public decimal TradeGroupAmountComission { get; set; }

        public decimal SubacquirerSpread { get; set; }

        public decimal RepresentativeSpread { get; set; }

        public DateTime? ComissionDate { get; set; }

        public decimal SubacquirerAntecipation { get; set; }

        public decimal RepresentativeAntecipation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercUrInstallments> CercUrInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceItem> MerchantBalanceItem { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantBalanceOperationSale> MerchantBalanceOperationSale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentInstallments> RtmPaymentInstallments { get; set; }

        public virtual Sale Sale { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleInstallmentSplits> SaleInstallmentSplits { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrPagamentoChargeback> UrPagamentoChargeback { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UrParcelas> UrParcelas { get; set; }

        public virtual SaleStatus SaleStatus { get; set; }

        public virtual SaleStatus SaleStatus1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleStatusHistorical> SaleStatusHistorical { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TransactionsConciliationLog> TransactionsConciliationLog { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AntecipationRequest> AntecipationRequest { get; set; }
    }
}
