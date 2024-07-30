namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercUrAccounts
    {
        [Key]
        public int CercUrAccountId { get; set; }

        public int UrPagamentosId { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountTaxId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ISPB { get; set; }

        [Required]
        [StringLength(8000)]
        public string BankCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string BranchNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string BranchCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string CercAccountType { get; set; }

        public decimal AmountUr { get; set; }

        public int CercUrId { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        public virtual CercUrs CercUrs { get; set; }
    }
}
