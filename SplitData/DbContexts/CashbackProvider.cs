namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CashbackProvider")]
    public partial class CashbackProvider
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashbackProvider()
        {
            CashbackProviderCustomers = new HashSet<CashbackProviderCustomers>();
        }

        public int CashbackProviderId { get; set; }

        [Required]
        [StringLength(8000)]
        public string Name { get; set; }

        public bool Active { get; set; }

        [StringLength(8000)]
        public string ProviderName { get; set; }

        [StringLength(8000)]
        public string SiteName { get; set; }

        [StringLength(8000)]
        public string Title { get; set; }

        [StringLength(8000)]
        public string SubTitle { get; set; }

        [StringLength(8000)]
        public string Image { get; set; }

        [StringLength(8000)]
        public string LogoTipo { get; set; }

        [StringLength(8000)]
        public string BaseColor { get; set; }

        [StringLength(8000)]
        public string FrontColor { get; set; }

        [StringLength(8000)]
        public string Favicon { get; set; }

        [StringLength(8000)]
        public string EmailDomain { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(250)]
        public string Address { get; set; }

        [StringLength(300)]
        public string UniqueTaxId { get; set; }

        [StringLength(8000)]
        public string Host { get; set; }

        [StringLength(8000)]
        public string Subdomain { get; set; }

        [StringLength(8000)]
        public string EmailName { get; set; }

        public int ClientId { get; set; }

        [StringLength(8000)]
        public string TwilioAccountSid { get; set; }

        [StringLength(8000)]
        public string TwilioAuthToken { get; set; }

        [StringLength(8000)]
        public string TwilioFromNumber { get; set; }

        [StringLength(8000)]
        public string SendGridUserName { get; set; }

        [StringLength(8000)]
        public string SendGridPassword { get; set; }

        public int? CurrencyId { get; set; }

        public decimal? SallerCashbackAmount { get; set; }

        public virtual Client Client { get; set; }

        public virtual Currency Currency { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProviderCustomers> CashbackProviderCustomers { get; set; }
    }
}
