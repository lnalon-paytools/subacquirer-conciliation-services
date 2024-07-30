namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackAnswer")]
    public partial class CashbackAnswer
    {
        public int CashbackAnswerId { get; set; }

        public int CashbackSurveyQuestionId { get; set; }

        public int CashbackSurveyId { get; set; }

        public int CashbackQuestionId { get; set; }

        public int CashbackSurveySentId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        [Required]
        [StringLength(255)]
        public string Answer { get; set; }

        public DateTime AnswerDate { get; set; }

        public virtual CashbackQuestion CashbackQuestion { get; set; }

        public virtual CashbackSurvey CashbackSurvey { get; set; }

        public virtual CashbackSurveyQuestion CashbackSurveyQuestion { get; set; }

        public virtual CashbackSurveySent CashbackSurveySent { get; set; }

        public virtual Customers Customers { get; set; }

        public virtual Merchants Merchants { get; set; }
    }
}
