namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmFilePayments
    {
        [Key]
        public int RtmFilePaymentId { get; set; }

        public int RtmFileId { get; set; }

        public int RtmPaymentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual RtmFiles RtmFiles { get; set; }

        public virtual RtmPayments RtmPayments { get; set; }
    }
}
