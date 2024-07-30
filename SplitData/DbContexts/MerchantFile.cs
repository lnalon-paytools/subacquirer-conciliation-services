namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantFile")]
    public partial class MerchantFile
    {
        [Key]
        public int FileId { get; set; }

        [Required]
        [StringLength(8000)]
        public string FileName { get; set; }

        public DateTime SendDate { get; set; }

        [Required]
        public byte[] File { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
