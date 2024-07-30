namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TimezoneAdjustmentRule")]
    public partial class TimezoneAdjustmentRule
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public int? TimezoneId { get; set; }

        public int? RuleNo { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? DateStart { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? DateEnd { get; set; }

        public bool? DaylightTransitionStartIsFixedDateRule { get; set; }

        public int? DaylightTransitionStartMonth { get; set; }

        public int? DaylightTransitionStartDay { get; set; }

        public int? DaylightTransitionStartWeek { get; set; }

        public int? DaylightTransitionStartDayOfWeek { get; set; }

        public TimeSpan? DaylightTransitionStartTimeOfDay { get; set; }

        public bool? DaylightTransitionEndIsFixedDateRule { get; set; }

        public int? DaylightTransitionEndMonth { get; set; }

        public int? DaylightTransitionEndDay { get; set; }

        public int? DaylightTransitionEndWeek { get; set; }

        public int? DaylightTransitionEndDayOfWeek { get; set; }

        public TimeSpan? DaylightTransitionEndTimeOfDay { get; set; }

        public int? DaylightDeltaSec { get; set; }

        public virtual Timezone Timezone { get; set; }
    }
}
