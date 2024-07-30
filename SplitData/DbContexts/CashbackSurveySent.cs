namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackSurveySent")]
    public partial class CashbackSurveySent
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackSurveySent()
        {
            CashbackAnswer = new HashSet<CashbackAnswer>();
        }

        public int CashbackSurveySentId { get; set; }

        public int? CashbackSurveyId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        [Required]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        public int? CashBackAccountTransactionId { get; set; }

        public DateTime SentDate { get; set; }

        public DateTime? RequestSentDate { get; set; }

        public virtual CashBackAccountTransaction CashBackAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        public virtual CashbackSurvey CashbackSurvey { get; set; }

        public virtual Customers Customers { get; set; }

        public virtual Merchants Merchants { get; set; }
    }
}
