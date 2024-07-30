namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeRates
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeRates()
        {
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativeBrandRates = new HashSet<TradeRepresentativeBrandRates>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
        }

        [Key]
        public int TradeRepresentativeRateId { get; set; }

        public int TradeRepresentativeId { get; set; }

        public int TradeRepresentativeRateTypeId { get; set; }

        public decimal AntecipationRate { get; set; }

        public decimal? ProfitPercentage { get; set; }

        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(200)]
        public string CreatedBy { get; set; }

        public DateTime? EndedDate { get; set; }

        [StringLength(200)]
        public string EndedBy { get; set; }

        public decimal AntecipationCost { get; set; }

        public decimal AntecipationSubCost { get; set; }

        public virtual TradeRepresentative TradeRepresentative { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBrandRates> TradeRepresentativeBrandRates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        public virtual TradeRepresentativeRateTypes TradeRepresentativeRateTypes { get; set; }
    }
}
