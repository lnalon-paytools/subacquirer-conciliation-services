namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LoginRegisterLogs
    {
        public int LoginRegisterLogsId { get; set; }

        [StringLength(20)]
        public string EndpointOrigin { get; set; }

        [StringLength(15)]
        public string TaxId { get; set; }

        [StringLength(40)]
        public string Password { get; set; }

        public DateTime? EventDate { get; set; }

        [StringLength(8000)]
        public string Payload { get; set; }

        [StringLength(128)]
        public string InviteHash { get; set; }

        [StringLength(4000)]
        public string PhoneNumber { get; set; }

        [StringLength(20)]
        public string DeviceOS { get; set; }

        [StringLength(20)]
        public string AppVersion { get; set; }

        public bool? EventSuccess { get; set; }
    }
}
