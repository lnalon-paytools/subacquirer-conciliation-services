namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AcquirerCodeMcc")]
    public partial class AcquirerCodeMcc
    {
        [Key]
        public int CodeMccId { get; set; }

        public int AcquirerCodeId { get; set; }

        public int MccId { get; set; }

        public virtual AcquirerCode AcquirerCode { get; set; }

        public virtual Mcc Mcc { get; set; }
    }
}
