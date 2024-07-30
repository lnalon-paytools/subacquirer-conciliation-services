namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercFiles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CercFiles()
        {
            CercFilesError = new HashSet<CercFilesError>();
        }

        [Key]
        public int CercFileId { get; set; }

        [Required]
        [StringLength(255)]
        public string Nome { get; set; }

        public int CercFileStatusId { get; set; }

        public DateTime DataReferencia { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual CercFileStatus CercFileStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CercFilesError> CercFilesError { get; set; }
    }
}
