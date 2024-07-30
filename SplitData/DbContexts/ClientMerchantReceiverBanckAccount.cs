namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ClientMerchantReceiverBanckAccount")]
    public partial class ClientMerchantReceiverBanckAccount
    {
        public int ClientMerchantReceiverBanckAccountId { get; set; }

        public int? ClientMerchantReceiverId { get; set; }

        [StringLength(10)]
        public string BankId { get; set; }

        [StringLength(8000)]
        public string LegalTaxName { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(8000)]
        public string AgencyNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string AgencyVerificationCode { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountNumber { get; set; }

        [Required]
        [StringLength(8000)]
        public string AccountVerificationCode { get; set; }

        public bool? Operation { get; set; }

        public bool? Default { get; set; }

        [StringLength(8000)]
        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool? Active { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual ClientMerchantReceivers ClientMerchantReceivers { get; set; }
    }
}
