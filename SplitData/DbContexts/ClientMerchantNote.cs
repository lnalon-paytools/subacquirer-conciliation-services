namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantNote")]
    public partial class ClientMerchantNote
    {
        public int ClientMerchantNoteId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Por { get; set; }

        [Required]
        [StringLength(8000)]
        public string Note { get; set; }

        public DateTime Date { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
