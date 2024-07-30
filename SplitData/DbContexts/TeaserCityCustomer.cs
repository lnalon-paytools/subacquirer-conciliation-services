namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TeaserCityCustomer")]
    public partial class TeaserCityCustomer
    {
        public int TeaserCityCustomerId { get; set; }

        [Required]
        [StringLength(128)]
        public string CustomerId { get; set; }

        public int TeaserCityId { get; set; }

        [StringLength(255)]
        public string City { get; set; }

        [StringLength(20)]
        public string State { get; set; }

        public DateTime? SubscriptionDate { get; set; }
    }
}
