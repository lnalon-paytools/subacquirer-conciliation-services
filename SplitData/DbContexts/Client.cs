namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Client")]
    public partial class Client
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Client()
        {
            CashbackProvider = new HashSet<CashbackProvider>();
            MarketPlaceAccount = new HashSet<MarketPlaceAccount>();
            SubAcquirersAccount = new HashSet<SubAcquirersAccount>();
        }

        public int ClientId { get; set; }

        [StringLength(250)]
        public string Url { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(250)]
        public string Address { get; set; }

        [Required]
        [StringLength(300)]
        public string Name { get; set; }

        [StringLength(300)]
        public string UniqueTaxId { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(150)]
        public string Email { get; set; }

        public int? EstablishmenTypeId { get; set; }

        public int? ParentClientId { get; set; }

        public int? TypeChannelSaleId { get; set; }

        [StringLength(8000)]
        public string LogoUrl { get; set; }

        public int? TimeZoneId { get; set; }

        [StringLength(8000)]
        public string Neighborhood { get; set; }

        [StringLength(8000)]
        public string Number { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        [StringLength(8000)]
        public string PostalCode { get; set; }

        [StringLength(8000)]
        public string Complement { get; set; }

        [StringLength(8000)]
        public string Instance { get; set; }

        [StringLength(8000)]
        public string Host { get; set; }

        [StringLength(8000)]
        public string Subdomain { get; set; }

        [StringLength(8000)]
        public string ClientCode { get; set; }

        public int? CurrencyId { get; set; }

        public int? SourceId { get; set; }

        [StringLength(8000)]
        public string ApiKey { get; set; }

        [StringLength(8000)]
        public string ApiActive { get; set; }

        public bool? SubAcquirer { get; set; }

        [StringLength(8000)]
        public string State { get; set; }

        [StringLength(8000)]
        public string CompanyName { get; set; }

        public int? CNS { get; set; }

        [StringLength(8000)]
        public string BaseColor { get; set; }

        public byte[] LogoImg { get; set; }

        public byte[] BannerImg { get; set; }

        [StringLength(8000)]
        public string BannerUrl { get; set; }

        [StringLength(8000)]
        public string BackgroundColor { get; set; }

        [StringLength(8000)]
        public string Color { get; set; }

        [StringLength(8000)]
        public string Logo { get; set; }

        [StringLength(1000)]
        public string BannerLoginUrl { get; set; }

        [StringLength(100)]
        public string BaseLoginColor { get; set; }

        public int? ResellerId { get; set; }

        public bool? CheckContract { get; set; }

        [StringLength(8000)]
        public string MaskContract { get; set; }

        public int? ValueIniContract { get; set; }

        public int? LastContract { get; set; }

        public int? MaxTicketPayment { get; set; }

        public int? MaxTicketArrear { get; set; }

        public int? Periodicity { get; set; }

        public int? ContractModalityId { get; set; }

        [StringLength(8000)]
        public string Agency { get; set; }

        [StringLength(8000)]
        public string Account { get; set; }

        [StringLength(8000)]
        public string DigitAgency { get; set; }

        [StringLength(8000)]
        public string DigitAccount { get; set; }

        public int? BankSlip { get; set; }

        [StringLength(8000)]
        public string Wallet { get; set; }

        [StringLength(8000)]
        public string Instructions { get; set; }

        [StringLength(8000)]
        public string TaxAccount { get; set; }

        public int? MaxDaysNegogiate { get; set; }

        public string ClientDescription { get; set; }

        public byte[] FavIcon { get; set; }

        public byte[] LoginBackgroundImg { get; set; }

        [StringLength(8000)]
        public string MyNumber { get; set; }

        [StringLength(8000)]
        public string DigitMyNumber { get; set; }

        public bool IsPagtrueTicket { get; set; }

        [StringLength(100)]
        public string Agreement { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProvider> CashbackProvider { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MarketPlaceAccount> MarketPlaceAccount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SubAcquirersAccount> SubAcquirersAccount { get; set; }
    }
}
