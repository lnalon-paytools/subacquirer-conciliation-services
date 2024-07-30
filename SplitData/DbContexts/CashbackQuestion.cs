namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackQuestion")]
    public partial class CashbackQuestion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackQuestion()
        {
            CashbackAnswer = new HashSet<CashbackAnswer>();
            CashbackSurveyQuestion = new HashSet<CashbackSurveyQuestion>();
        }

        public int CashbackQuestionId { get; set; }

        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(255)]
        public string Question { get; set; }

        [StringLength(255)]
        public string Icons { get; set; }

        [StringLength(255)]
        public string Answer { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveyQuestion> CashbackSurveyQuestion { get; set; }
    }
}
