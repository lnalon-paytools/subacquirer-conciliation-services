namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TradeRepresentativeBrandRates
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TradeRepresentativeBrandRates()
        {
            TradeRepresentativeBalanceInstallments = new HashSet<TradeRepresentativeBalanceInstallments>();
            TradeRepresentativePaymentInstallments = new HashSet<TradeRepresentativePaymentInstallments>();
        }

        [Key]
        public int TradeRepresentativeBrandRateId { get; set; }

        public int TradeRepresentativeRateId { get; set; }

        public int BrandId { get; set; }

        public int ProfileId { get; set; }

        public decimal Rate { get; set; }

        public decimal FinalRate { get; set; }

        [Required]
        [StringLength(255)]
        public string CreatedBy { get; set; }

        [Required]
        [StringLength(255)]
        public string DeletedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public virtual Brand Brand { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativeBalanceInstallments> TradeRepresentativeBalanceInstallments { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TradeRepresentativePaymentInstallments> TradeRepresentativePaymentInstallments { get; set; }

        public virtual TradeRepresentativeRates TradeRepresentativeRates { get; set; }
    }
}
