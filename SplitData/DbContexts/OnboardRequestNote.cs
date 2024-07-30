namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardRequestNote")]
    public partial class OnboardRequestNote
    {
        public int OnboardRequestNoteId { get; set; }

        public int OnboardRequestId { get; set; }

        public int OnboardProcessUserId { get; set; }

        [StringLength(8000)]
        public string Note { get; set; }

        public virtual OnboardRequest OnboardRequest { get; set; }

        public virtual OnboardUser OnboardUser { get; set; }
    }
}
