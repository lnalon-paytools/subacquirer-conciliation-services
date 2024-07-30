namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackInviteLink")]
    public partial class CashbackInviteLink
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackInviteLink()
        {
            CashBackInvites = new HashSet<CashBackInvites>();
            CashbackInviteLinkCustomers = new HashSet<CashbackInviteLinkCustomers>();
        }

        [Key]
        public int CashbackInviteLinkBaseId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        public bool Active { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public decimal DefaultAmountIndicated { get; set; }

        public int RegisteredNumber { get; set; }

        public decimal DefaultRegisteredAmount { get; set; }

        public int QtdCustomer { get; set; }

        [StringLength(8000)]
        public string Code { get; set; }

        [StringLength(8000)]
        public string StatementDescription { get; set; }

        [Required]
        [StringLength(15)]
        public string CashBackTransactionTypeId { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(8000)]
        public string Type { get; set; }

        [StringLength(128)]
        public string CustomerId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackInvites> CashBackInvites { get; set; }

        public virtual CashBackTransactionType CashBackTransactionType { get; set; }

        public virtual Customers Customers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackInviteLinkCustomers> CashbackInviteLinkCustomers { get; set; }
    }
}
