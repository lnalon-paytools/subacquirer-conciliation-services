namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AzureSQLMaintenanceCMDQueue")]
    public partial class AzureSQLMaintenanceCMDQueue
    {
        public int ID { get; set; }

        public string txtCMD { get; set; }

        public string ExtraInfo { get; set; }
    }
}
