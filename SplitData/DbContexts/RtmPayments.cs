namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class RtmPayments
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RtmPayments()
        {
            RtmFilePayments = new HashSet<RtmFilePayments>();
            RtmPaymentErrors = new HashSet<RtmPaymentErrors>();
            RtmPaymentInstallments = new HashSet<RtmPaymentInstallments>();
            RtmPaymentStatusHistories = new HashSet<RtmPaymentStatusHistories>();
        }

        [Key]
        public int RtmPaymentId { get; set; }

        public int RtmTransferFormId { get; set; }

        public int RtmFileTypeId { get; set; }

        public int RtmPointOfSaleTypeId { get; set; }

        public int RtmMovementTypeId { get; set; }

        [Required]
        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int BrandId { get; set; }

        public int SaleTypeId { get; set; }

        public Guid MerchantBankAccountId { get; set; }

        public int LiquidationBankAccountId { get; set; }

        [Required]
        [StringLength(255)]
        public string MerchantName { get; set; }

        [Required]
        [StringLength(255)]
        public string MerchantTaxId { get; set; }

        [Required]
        [StringLength(8)]
        public string IspbLiquidationBank { get; set; }

        [Required]
        [StringLength(8)]
        public string IspbMerchantBank { get; set; }

        public bool IsCercPayment { get; set; }

        public int RtmBrandId { get; set; }

        public DateTime? PaymentDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int RtmStatusId { get; set; }

        public int? Ap8EfeitosContratoId { get; set; }

        public virtual Ap8EfeitosContrato Ap8EfeitosContrato { get; set; }

        public virtual BankAccount BankAccount { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual MerchantBankAccount MerchantBankAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmFilePayments> RtmFilePayments { get; set; }

        public virtual RtmFileTypes RtmFileTypes { get; set; }

        public virtual RtmMovementTypes RtmMovementTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentErrors> RtmPaymentErrors { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentInstallments> RtmPaymentInstallments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RtmPaymentStatusHistories> RtmPaymentStatusHistories { get; set; }

        public virtual RtmPointOfSaleTypes RtmPointOfSaleTypes { get; set; }

        public virtual RtmStatuses RtmStatuses { get; set; }

        public virtual RtmTransferForms RtmTransferForms { get; set; }

        public virtual SaleType SaleType { get; set; }
    }
}
