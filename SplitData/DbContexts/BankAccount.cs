namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BankAccount")]
    public partial class BankAccount
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BankAccount()
        {
            RtmPayments = new HashSet<RtmPayments>();
            BankFileConfiguration = new HashSet<BankFileConfiguration>();
            BankFiles = new HashSet<BankFiles>();
        }

        public int BankAccountId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        [Required]
        [StringLength(8000)]
        public string TaxId { get; set; }

        [Required]
        [StringLength(10)]
        public string BankId { get; set; }

        [StringLength(8000)]
        public string FTPUser { get; set; }

        [StringLength(8000)]
        public string FTPKey { get; set; }

        [StringLength(8000)]
        public string FTPFolder { get; set; }

        [StringLength(8000)]
        public string AccountNumber { get; set; }

        [StringLength(8000)]
        public string AccountDigit { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? FinishDate { get; set; }

        [StringLength(8000)]
        public string CreatedBy { get; set; }

        [StringLength(8000)]
        public string AgencyNumber { get; set; }

        [StringLength(8000)]
        public string AgencyDigit { get; set; }

        [StringLength(8000)]
        public string Convenio { get; set; }

        [StringLength(8000)]
        public string Host { get; set; }

        public bool? IsRtmAccount { get; set; }

        public virtual Bank Bank { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPayments> RtmPayments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BankFileConfiguration> BankFileConfiguration { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BankFiles> BankFiles { get; set; }
    }
}
