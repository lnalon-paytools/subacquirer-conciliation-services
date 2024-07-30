namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeBalanceInstallments
    {
        [Key]
        public int TradeRepresentativeBalanceInstallmentId { get; set; }

        public int TradeRepresentativeBalanceId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public int TradeRepresentativeRateId { get; set; }

        public int? TradeRepresentativeBrandRateId { get; set; }

        public int TradeRepresentativeRateTypeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int SaleId { get; set; }

        public int InstallmentId { get; set; }

        public decimal GrossAmount { get; set; }

        public decimal NetAmount { get; set; }

        public decimal AcquirerAmount { get; set; }

        public decimal AntecipatedAmount { get; set; }

        public decimal SubacquirerSpread { get; set; }

        public decimal SubacquirerAntecipatedSpread { get; set; }

        public decimal SubacquirerMdrSpread { get; set; }

        public decimal RepresentativeSpread { get; set; }

        public decimal RepresentativeAntecipatedSpread { get; set; }

        public decimal RepresentativeMdrSpread { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Sale Sale { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        public virtual TradeRepresentativeBalances TradeRepresentativeBalances { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }

        public virtual TradeRepresentativeRates TradeRepresentativeRates { get; set; }

        public virtual TradeRepresentativeBrandRates TradeRepresentativeBrandRates { get; set; }

        public virtual TradeRepresentativeRateTypes TradeRepresentativeRateTypes { get; set; }
    }
}
