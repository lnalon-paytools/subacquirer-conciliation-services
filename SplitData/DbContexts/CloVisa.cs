namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CloVisa")]
    public partial class CloVisa
    {
        public int CloVisaId { get; set; }

        [StringLength(8000)]
        public string TransactionJson { get; set; }

        public DateTime? RequestDate { get; set; }
    }
}
