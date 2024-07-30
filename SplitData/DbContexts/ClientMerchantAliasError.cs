namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantAliasError")]
    public partial class ClientMerchantAliasError
    {
        public int ClientMerchantAliasErrorId { get; set; }

        public int ClientMerchantAliasId { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorMessage { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ClientMerchantAlias ClientMerchantAlias { get; set; }
    }
}
