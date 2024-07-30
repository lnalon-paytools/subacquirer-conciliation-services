namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TradeRepresentativeGroupPortal")]
    public partial class TradeRepresentativeGroupPortal
    {
        public int? CompanyId { get; set; }

        [StringLength(8000)]
        public string Metadata { get; set; }

        [StringLength(8000)]
        public string Dns { get; set; }

        [StringLength(8000)]
        public string ProviderDns { get; set; }

        [StringLength(8000)]
        public string Style { get; set; }

        public bool Debug { get; set; }

        public int Id { get; set; }

        public bool? Active { get; set; }

        public int? TradeRepresentativeGroupId { get; set; }

        public virtual TradeRepresentativeGroup TradeRepresentativeGroup { get; set; }
    }
}
