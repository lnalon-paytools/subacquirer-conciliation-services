namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashBackAccountTransactionData")]
    public partial class CashBackAccountTransactionData
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashBackAccountTransactionData()
        {
            CashBackDailyTransactionByCustomer = new HashSet<CashBackDailyTransactionByCustomer>();
        }

        public int CashBackAccountTransactionDataId { get; set; }

        [StringLength(8000)]
        public string PaymentCode { get; set; }

        [StringLength(8000)]
        public string Bin { get; set; }

        [StringLength(8000)]
        public string Last4 { get; set; }

        [StringLength(8000)]
        public string CardHolder { get; set; }

        [StringLength(8000)]
        public string Expirantion_date { get; set; }

        [StringLength(8000)]
        public string Type { get; set; }

        public int? Installments { get; set; }

        [StringLength(8000)]
        public string FinancialInstitution { get; set; }

        public int CashBackAccountTransactionId { get; set; }

        [StringLength(8000)]
        public string Brand { get; set; }

        public virtual CashBackAccountTransaction CashBackAccountTransaction { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashBackDailyTransactionByCustomer> CashBackDailyTransactionByCustomer { get; set; }
    }
}
