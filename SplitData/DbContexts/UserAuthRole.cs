namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserAuthRole")]
    public partial class UserAuthRole
    {
        public int Id { get; set; }

        public int UserAuthId { get; set; }

        [StringLength(8000)]
        public string Role { get; set; }

        [StringLength(8000)]
        public string Permission { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }

        public int? RefId { get; set; }

        [StringLength(8000)]
        public string RefIdStr { get; set; }

        public string Meta { get; set; }
    }
}
