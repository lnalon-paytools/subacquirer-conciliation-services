namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CustumersComments
    {
        public int CustumersCommentsId { get; set; }

        [Required]
        [StringLength(8000)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string CustumersCommentsComment { get; set; }

        public DateTime CustumersCommentsDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string CustumersCommentedId { get; set; }

        public bool CustumersCommentsActive { get; set; }
    }
}
