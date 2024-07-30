namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransferer")]
    public partial class CashBackAccountTransferer
    {
        public int CashBackAccountTransfererId { get; set; }

        [Required]
        [StringLength(8000)]
        public string PhoneNumber { get; set; }

        public decimal Amount { get; set; }

        public bool IsCustomer { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public bool IsAmountTranfered { get; set; }

        [StringLength(8000)]
        public string CustomerTransferedId { get; set; }

        [StringLength(8000)]
        public string FormatedPhone { get; set; }

        [StringLength(8000)]
        public string PhoneDDD { get; set; }

        [StringLength(8000)]
        public string OperationId { get; set; }
    }
}
