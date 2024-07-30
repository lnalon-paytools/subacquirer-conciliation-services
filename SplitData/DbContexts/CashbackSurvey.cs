namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackSurvey")]
    public partial class CashbackSurvey
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackSurvey()
        {
            CashbackAnswer = new HashSet<CashbackAnswer>();
            CashbackSurveyQuestion = new HashSet<CashbackSurveyQuestion>();
            CashbackSurveySent = new HashSet<CashbackSurveySent>();
        }

        public int CashbackSurveyId { get; set; }

        [StringLength(100)]
        public string Title { get; set; }

        public DateTime CreateDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveyQuestion> CashbackSurveyQuestion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveySent> CashbackSurveySent { get; set; }
    }
}
