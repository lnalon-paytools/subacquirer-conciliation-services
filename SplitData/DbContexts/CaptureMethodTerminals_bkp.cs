namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CaptureMethodTerminals_bkp
    {
        [Key]
        [Column(Order = 0)]
        public int CaptureMethodTerminalsId { get; set; }

        public int? MobileSimCardId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TerminalId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long CaptureMethodId { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public DateTime? ActivationDate { get; set; }

        public bool? Active { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(36)]
        public string Subkey { get; set; }

        [StringLength(8000)]
        public string LogicalNumberId { get; set; }

        public DateTime? DeactivateDate { get; set; }

        [StringLength(8000)]
        public string PlataformId { get; set; }
    }
}
