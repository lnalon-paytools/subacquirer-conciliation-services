namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OnBoardActivityTarget")]
    public partial class OnBoardActivityTarget
    {
        public int OnBoardActivityTargetId { get; set; }

        public int OnboardTargetId { get; set; }

        public int OnBoardActivityId { get; set; }

        public int OnboardGroupId { get; set; }

        public virtual OnBoardActivity OnBoardActivity { get; set; }

        public virtual OnboardGroup OnboardGroup { get; set; }

        public virtual OnboardTarget OnboardTarget { get; set; }
    }
}
