namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BoletoNegotiation")]
    public partial class BoletoNegotiation
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BoletoNegotiation()
        {
            SaleBoleto = new HashSet<SaleBoleto>();
        }

        public int BoletoNegotiationId { get; set; }

        public int BoletoMdrId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? FlatRateDiscount { get; set; }

        public decimal? PercentageRateDiscount { get; set; }

        public long? CaptureMethodId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual BoletoMdr BoletoMdr { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SaleBoleto> SaleBoleto { get; set; }
    }
}
