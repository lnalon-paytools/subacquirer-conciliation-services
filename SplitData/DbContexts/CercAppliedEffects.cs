namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercAppliedEffects
    {
        [Key]
        public int CercAppliedEffectId { get; set; }

        [StringLength(8000)]
        public string Protocol { get; set; }

        [StringLength(8000)]
        public string EffectsIndicator { get; set; }

        [StringLength(8000)]
        public string EntityRegisterTaxId { get; set; }

        public short? EffectType { get; set; }

        [StringLength(8000)]
        public string RecipientTaxId { get; set; }

        public short? DivisionRules { get; set; }

        public decimal? CommitedAmount { get; set; }

        [StringLength(8000)]
        public string AccountPaymentTaxId { get; set; }

        [StringLength(8000)]
        public string AccountType { get; set; }

        [StringLength(8000)]
        public string ISPB { get; set; }

        [Required]
        [StringLength(8000)]
        public string BankId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Branch { get; set; }

        [Required]
        [StringLength(8000)]
        public string BranchCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountCode { get; set; }

        public int CercContractEffectId { get; set; }

        public virtual CercContractEffects CercContractEffects { get; set; }
    }
}
