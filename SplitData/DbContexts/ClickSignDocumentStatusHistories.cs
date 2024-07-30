namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClickSignDocumentStatusHistories
    {
        [Key]
        public int ClickSignDocumentStatusHistoryId { get; set; }

        public int ClickSignDocumentId { get; set; }

        public int ClickSignDocumentStatusId { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ClickSignDocuments ClickSignDocuments { get; set; }

        public virtual ClickSignDocumentStatuses ClickSignDocumentStatuses { get; set; }
    }
}
