namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CustomerRequests
    {
        [Key]
        public int CustomerRequestId { get; set; }

        public int Quantity { get; set; }

        [Required]
        [StringLength(8000)]
        public string Street { get; set; }

        [Required]
        [StringLength(8000)]
        public string City { get; set; }

        [Required]
        [StringLength(8000)]
        public string State { get; set; }

        [StringLength(8000)]
        public string PostalCode { get; set; }

        [StringLength(8000)]
        public string Country { get; set; }

        [StringLength(8000)]
        public string Complement { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public bool Active { get; set; }

        public int CustomerRequestStatusId { get; set; }

        public int CustomerRequestTypeId { get; set; }

        public int? TerminalModelId { get; set; }

        public int? MobileCarrierId { get; set; }

        public int? AddressNumber { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? TerminalModelTerminalModelId { get; set; }

        public int? MobileCarrierMobileCarrierId { get; set; }

        [StringLength(8000)]
        public string Details { get; set; }

        [StringLength(8000)]
        public string Neighborhood { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }

        public virtual CustomerRequestStatus CustomerRequestStatus { get; set; }

        public virtual CustomerRequestTypes CustomerRequestTypes { get; set; }

        public virtual MobileCarrier MobileCarrier { get; set; }

        public virtual TerminalModel TerminalModel { get; set; }
    }
}
