namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantDocument")]
    public partial class MerchantDocument
    {
        public int MerchantDocumentId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        [StringLength(8000)]
        public string DocumentName { get; set; }

        public byte[] Document { get; set; }

        [StringLength(8000)]
        public string TypeDocument { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string DocumentUrl { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
