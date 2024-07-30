namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackAccountTransactionRating")]
    public partial class CashbackAccountTransactionRating
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackAccountTransactionRating()
        {
            CashbackAccountTransactionRatingTags = new HashSet<CashbackAccountTransactionRatingTags>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CashbackAccountTransactionId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Commentary { get; set; }

        public int Rating { get; set; }

        public decimal? AverageRating { get; set; }

        public virtual CashBackAccountTransaction CashBackAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionRatingTags> CashbackAccountTransactionRatingTags { get; set; }
    }
}
