namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CercFilesError")]
    public partial class CercFilesError
    {
        public int CercFilesErrorId { get; set; }

        public int CercFileId { get; set; }

        [Required]
        [StringLength(255)]
        public string ErrorMessage { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual CercFiles CercFiles { get; set; }
    }
}
