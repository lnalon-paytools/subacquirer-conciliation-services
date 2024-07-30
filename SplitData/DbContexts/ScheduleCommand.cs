namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ScheduleCommand")]
    public partial class ScheduleCommand
    {
        public int ScheduleCommandId { get; set; }

        [Required]
        [StringLength(256)]
        public string Command { get; set; }

        [Required]
        [StringLength(128)]
        public string CommandKey { get; set; }

        [Required]
        [StringLength(128)]
        public string ErrorMessage { get; set; }

        [Required]
        [StringLength(128)]
        public string SuccessMessage { get; set; }

        [StringLength(256)]
        public string SlackPayload { get; set; }
    }
}
