namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CalendarHolidays
    {
        public int CalendarHolidaysId { get; set; }

        [StringLength(40)]
        public string Country { get; set; }

        [StringLength(5)]
        public string State { get; set; }

        public DateTime? HolidayDate { get; set; }

        [StringLength(50)]
        public string HolidayName { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        public int? TypeCode { get; set; }
    }
}
