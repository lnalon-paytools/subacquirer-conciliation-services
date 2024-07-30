namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TerminalHistorical")]
    public partial class TerminalHistorical
    {
        public int TerminalHistoricalId { get; set; }

        public int TerminalId { get; set; }

        public DateTime InitialDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual Terminal Terminal { get; set; }
    }
}
