namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnboardRequestAction")]
    public partial class OnboardRequestAction
    {
        public int OnboardRequestActionId { get; set; }

        public int OnboardRequestId { get; set; }

        public int OnBoardActionId { get; set; }

        public int OnBoardTransitionId { get; set; }

        public bool IsActive { get; set; }

        public bool IsComplete { get; set; }

        public virtual OnBoardAction OnBoardAction { get; set; }

        public virtual OnboardRequest OnboardRequest { get; set; }

        public virtual OnBoardTransition OnBoardTransition { get; set; }
    }
}
