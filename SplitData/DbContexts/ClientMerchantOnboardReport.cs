namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantOnboardReport")]
    public partial class ClientMerchantOnboardReport
    {
        public int ClientMerchantOnboardReportId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Status { get; set; }

        [Required]
        [StringLength(8000)]
        public string Result { get; set; }

        [Required]
        [StringLength(8000)]
        public string ReportId { get; set; }

        [StringLength(8000)]
        public string Canal { get; set; }

        [StringLength(8000)]
        public string Validation { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
