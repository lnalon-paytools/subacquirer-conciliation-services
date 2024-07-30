namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TransactionProfileBrand")]
    public partial class TransactionProfileBrand
    {
        [Key]
        public int ProfileBrandId { get; set; }

        public int ProfileId { get; set; }

        public int BrandId { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
