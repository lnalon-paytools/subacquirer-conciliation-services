namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MerchantCoverImages
    {
        public int MerchantCoverImagesId { get; set; }

        [StringLength(16)]
        public string id { get; set; }

        [StringLength(16)]
        public string uri { get; set; }

        public byte[] Image { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        public virtual Merchants Merchants { get; set; }
    }
}
