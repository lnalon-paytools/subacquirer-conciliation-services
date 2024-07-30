namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AdiqFiles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AdiqFiles()
        {
            AdiqFileItems = new HashSet<AdiqFileItems>();
        }

        [Key]
        public int AdiqFileId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public DateTime FileDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool Active { get; set; }

        public bool? Reprocess { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AdiqFileItems> AdiqFileItems { get; set; }
    }
}
