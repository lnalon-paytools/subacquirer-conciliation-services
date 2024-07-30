namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MerchantExtraData")]
    public partial class MerchantExtraData
    {
        [Key]
        public int ExtraDataId { get; set; }

        [StringLength(8000)]
        public string Key { get; set; }

        [StringLength(8000)]
        public string Value { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? ExtraDataPresetId { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual ExtraDataPreset ExtraDataPreset { get; set; }
    }
}
