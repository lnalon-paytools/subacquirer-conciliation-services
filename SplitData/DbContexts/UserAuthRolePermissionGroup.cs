namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserAuthRolePermissionGroup")]
    public partial class UserAuthRolePermissionGroup
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        public string Roles { get; set; }
    }
}
