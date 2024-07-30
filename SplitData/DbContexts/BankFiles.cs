namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BankFiles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BankFiles()
        {
            MerchantPayment = new HashSet<MerchantPayment>();
        }

        [Key]
        public int BankFileId { get; set; }

        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(8000)]
        public string FileName { get; set; }

        [Required]
        [StringLength(8000)]
        public string SendBy { get; set; }

        [Required]
        [StringLength(8000)]
        public string FTPPath { get; set; }

        [Required]
        [StringLength(8000)]
        public string StoragePath { get; set; }

        public DateTime? ReturnDate { get; set; }

        public DateTime? CreatedForDate { get; set; }

        [StringLength(10)]
        public string BankId { get; set; }

        public int? BankAccountId { get; set; }

        public virtual Bank Bank { get; set; }

        public virtual BankAccount BankAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantPayment> MerchantPayment { get; set; }
    }
}
