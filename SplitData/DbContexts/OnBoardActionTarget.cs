namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardActionTarget")]
    public partial class OnBoardActionTarget
    {
        public int OnBoardActionTargetId { get; set; }

        public int OnboardTargetId { get; set; }

        public int OnBoardActionId { get; set; }

        public int OnboardGroupId { get; set; }

        public virtual OnBoardAction OnBoardAction { get; set; }

        public virtual OnboardGroup OnboardGroup { get; set; }

        public virtual OnboardTarget OnboardTarget { get; set; }
    }
}
