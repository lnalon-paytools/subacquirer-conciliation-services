namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProductList")]
    public partial class ProductList
    {
        public int ProductListId { get; set; }

        [Required]
        [StringLength(100)]
        public string ListName { get; set; }

        [StringLength(100)]
        public string ListTag { get; set; }

        public int? ListOrder { get; set; }
    }
}
