namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantOnboardingCaptureMethodRates
    {
        [Key]
        public int ClientMerchantOnboardingCaptureMethodRateId { get; set; }

        public int ClientMerchantOnboardingCaptureMethodId { get; set; }

        public int BrandId { get; set; }

        public int? MdrId { get; set; }

        public decimal Rate { get; set; }

        public decimal FinalRate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public Guid? MdrOnboardingId { get; set; }

        public int? ProfileId { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual ClientMerchantOnboardingCaptureMethods ClientMerchantOnboardingCaptureMethods { get; set; }

        public virtual Mdr Mdr { get; set; }

        public virtual MdrOnboarding MdrOnboarding { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
