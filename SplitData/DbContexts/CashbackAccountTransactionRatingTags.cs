namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CashbackAccountTransactionRatingTags
    {
        [Required]
        [StringLength(8000)]
        public string Tag { get; set; }

        public int CashbackAccountTransactionRatingId { get; set; }

        [Key]
        public int RatingTagsId { get; set; }

        public virtual CashbackAccountTransactionRating CashbackAccountTransactionRating { get; set; }
    }
}
