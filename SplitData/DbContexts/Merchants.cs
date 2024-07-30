namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Merchants
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Merchants()
        {
            CashbackAccountTransactionProducts = new HashSet<CashbackAccountTransactionProducts>();
            CashbackAnswer = new HashSet<CashbackAnswer>();
            CashbackProductMerchant = new HashSet<CashbackProductMerchant>();
            CashbackSurveySent = new HashSet<CashbackSurveySent>();
            ClientMerchantsCashBack = new HashSet<ClientMerchantsCashBack>();
            MerchantCoverImages = new HashSet<MerchantCoverImages>();
            MerchantsRatings = new HashSet<MerchantsRatings>();
        }

        [Key]
        [StringLength(8000)]
        public string MerchantId { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(256)]
        public string AddrLine1 { get; set; }

        [StringLength(256)]
        public string AddrLine2 { get; set; }

        [StringLength(64)]
        public string City { get; set; }

        [StringLength(32)]
        public string PhoneNumber { get; set; }

        public byte[] Thumbnail { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        public int? AvgRating { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DbGeography Geog { get; set; }

        [StringLength(64)]
        public string Category { get; set; }

        public int? EstablishmenTypeId { get; set; }

        [StringLength(32)]
        public string State { get; set; }

        [StringLength(32)]
        public string Country { get; set; }

        [StringLength(16)]
        public string PostalCode { get; set; }

        [StringLength(32)]
        public string TaxId { get; set; }

        public bool? Isactive { get; set; }

        public bool? ShowInApp { get; set; }

        public string PaymentMethods { get; set; }

        [StringLength(8000)]
        public string OBS { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAccountTransactionProducts> CashbackAccountTransactionProducts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackAnswer> CashbackAnswer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackProductMerchant> CashbackProductMerchant { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CashbackSurveySent> CashbackSurveySent { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantsCashBack> ClientMerchantsCashBack { get; set; }

        public virtual EstablishmenTypes EstablishmenTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantCoverImages> MerchantCoverImages { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MerchantsRatings> MerchantsRatings { get; set; }
    }
}
