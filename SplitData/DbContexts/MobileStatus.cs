namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MobileStatus
    {
        [StringLength(8000)]
        public string Name { get; set; }

        public bool? CanShowInEdit { get; set; }

        public int MobileStatusId { get; set; }
    }
}
