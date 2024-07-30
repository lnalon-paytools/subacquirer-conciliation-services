namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmPaymentErrors
    {
        [Key]
        public int RtmPaymentErrorId { get; set; }

        public int RtmPaymentId { get; set; }

        public int RtmFileId { get; set; }

        [Required]
        [StringLength(255)]
        public string Field { get; set; }

        [Required]
        [StringLength(255)]
        public string Code { get; set; }

        [Required]
        [StringLength(255)]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual RtmFiles RtmFiles { get; set; }

        public virtual RtmPayments RtmPayments { get; set; }
    }
}
