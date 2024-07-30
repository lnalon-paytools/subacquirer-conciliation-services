namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantGroupUsers
    {
        [Key]
        public int ClientMerchantGroupUserID { get; set; }

        public int? MerchantGroupId { get; set; }

        public int? ClientMerchantPortalUserId { get; set; }

        public virtual ClientMerchantPortalUsers ClientMerchantPortalUsers { get; set; }

        public virtual MerchantGroups MerchantGroups { get; set; }
    }
}
