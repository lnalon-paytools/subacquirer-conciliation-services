namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class StoneTransactions
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string StoneCode { get; set; }

        [StringLength(15)]
        public string Atk { get; set; }

        [StringLength(100)]
        public string Itk { get; set; }

        [StringLength(20)]
        public string TransactionType { get; set; }

        public decimal? Amount { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(50)]
        public string Brand { get; set; }

        [StringLength(20)]
        public string TransactionStatus { get; set; }

        [StringLength(100)]
        public string StatusDescription { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string FantasyName { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
    }
}
