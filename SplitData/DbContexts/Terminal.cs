namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Terminal")]
    public partial class Terminal
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Terminal()
        {
            CaptureMethodTerminals = new HashSet<CaptureMethodTerminals>();
            Installations = new HashSet<Installations>();
            TerminalHistorical = new HashSet<TerminalHistorical>();
        }

        public int TerminalId { get; set; }

        [Required]
        [StringLength(25)]
        public string SerialNumber { get; set; }

        public int TerminalModelId { get; set; }

        public bool? Active { get; set; }

        public int? TerminalStatusId { get; set; }

        public int? PlataformTypeId { get; set; }

        [StringLength(8000)]
        public string PlataformId { get; set; }

        public bool? IsBought { get; set; }

        [StringLength(8000)]
        public string OBS { get; set; }

        public int? StockId { get; set; }

        public int? DepartmentId { get; set; }

        public bool ToRetire { get; set; }

        [StringLength(8000)]
        public string Color { get; set; }

        [StringLength(8000)]
        public string Charger { get; set; }

        [StringLength(8000)]
        public string Version { get; set; }

        [StringLength(8000)]
        public string Lid { get; set; }

        public DateTime? LastSaleDate { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? LastStockAt { get; set; }

        [StringLength(255)]
        public string CreatedBy { get; set; }

        [StringLength(255)]
        public string NumeroDeNotaFiscal { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CaptureMethodTerminals> CaptureMethodTerminals { get; set; }

        public virtual Department Department { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Installations> Installations { get; set; }

        public virtual Stock Stock { get; set; }

        public virtual TerminalModel TerminalModel { get; set; }

        public virtual TerminalPlataform TerminalPlataform { get; set; }

        public virtual TerminalStatus TerminalStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TerminalHistorical> TerminalHistorical { get; set; }
    }
}
