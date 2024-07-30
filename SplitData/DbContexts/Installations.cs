namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Installations
    {
        [Key]
        public int InstallationId { get; set; }

        public bool Completed { get; set; }

        public long CaptureMethodId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ExpectedDate { get; set; }

        public int TerminalId { get; set; }

        public int? MobileSimCardId { get; set; }

        [StringLength(500)]
        public string TrackUri { get; set; }

        [StringLength(500)]
        public string TrackNumber { get; set; }

        public bool? GeneratedLabel { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantCaptureMethod MerchantCaptureMethod { get; set; }

        public virtual MobileSimCard MobileSimCard { get; set; }

        public virtual Terminal Terminal { get; set; }
    }
}
