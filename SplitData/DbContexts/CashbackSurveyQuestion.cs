namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackSurveyQuestion")]
    public partial class CashbackSurveyQuestion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackSurveyQuestion()
        {
            CashbackAnswer = new HashSet<CashbackAnswer>();
        }

        public int CashbackSurveyQuestionId { get; set; }

        public int CashbackSurveyId { get; set; }

        public int CashbackQuestionId { get; set; }

        public int? QuestionOrder { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        public virtual CashbackQuestion CashbackQuestion { get; set; }

        public virtual CashbackSurvey CashbackSurvey { get; set; }
    }
}
