namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PaymentGatewayTransaction")]
    public partial class PaymentGatewayTransaction
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PaymentGatewayTransaction()
        {
            Sale = new HashSet<Sale>();
        }

        [Key]
        public int GatewayTransactionId { get; set; }

        [StringLength(8000)]
        public string Nsu { get; set; }

        [StringLength(8000)]
        public string AcquirerNsu { get; set; }

        public decimal? Value { get; set; }

        public int? Parcels { get; set; }

        [StringLength(8000)]
        public string ResponseCode { get; set; }

        [StringLength(8000)]
        public string AuthorizationNumber { get; set; }

        [StringLength(8000)]
        public string Terminal { get; set; }

        [StringLength(8000)]
        public string TerminalSerialNumber { get; set; }

        public int GatewayStatusId { get; set; }

        public int PaymentGatewayId { get; set; }

        [StringLength(8000)]
        public string Acquirer { get; set; }

        public DateTime? Date { get; set; }

        public int? HostResponseId { get; set; }

        [StringLength(6)]
        public string HostResponse { get; set; }

        public int? AcquirersId { get; set; }

        public int? InstallmentQtd { get; set; }

        [StringLength(8000)]
        public string AuthorizationCode { get; set; }

        [StringLength(48)]
        public string CaptureMode { get; set; }

        [StringLength(8000)]
        public string EstablishmentCode { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Mid { get; set; }

        [StringLength(8000)]
        public string CardNumber { get; set; }

        [StringLength(8000)]
        public string InfoTransaction { get; set; }

        [StringLength(8000)]
        public string Product { get; set; }

        public int? BrandId { get; set; }

        [StringLength(8000)]
        public string AquirerLogical { get; set; }

        [StringLength(8000)]
        public string AcquirerCode { get; set; }

        public int? AcquirerMerchantCodeId { get; set; }

        public virtual Acquirer Acquirer1 { get; set; }

        public virtual AcquirerHostResponse AcquirerHostResponse { get; set; }

        public virtual AcquirerMerchantCode AcquirerMerchantCode { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual GatewayStatus GatewayStatus { get; set; }

        public virtual PaymentGateway PaymentGateway { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sale> Sale { get; set; }
    }
}
