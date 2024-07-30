namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UserAuthDetails
    {
        public int Id { get; set; }

        public int UserAuthId { get; set; }

        [StringLength(8000)]
        public string Provider { get; set; }

        [StringLength(8000)]
        public string UserId { get; set; }

        [StringLength(8000)]
        public string UserName { get; set; }

        [StringLength(8000)]
        public string FullName { get; set; }

        [StringLength(8000)]
        public string DisplayName { get; set; }

        [StringLength(8000)]
        public string FirstName { get; set; }

        [StringLength(8000)]
        public string LastName { get; set; }

        [StringLength(8000)]
        public string Company { get; set; }

        [StringLength(8000)]
        public string Email { get; set; }

        [StringLength(8000)]
        public string PhoneNumber { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(8000)]
        public string BirthDateRaw { get; set; }

        [StringLength(8000)]
        public string Address { get; set; }

        [StringLength(8000)]
        public string Address2 { get; set; }

        [StringLength(8000)]
        public string City { get; set; }

        [StringLength(8000)]
        public string State { get; set; }

        [StringLength(8000)]
        public string Country { get; set; }

        [StringLength(8000)]
        public string Culture { get; set; }

        [StringLength(8000)]
        public string Gender { get; set; }

        [StringLength(8000)]
        public string Language { get; set; }

        [StringLength(8000)]
        public string MailAddress { get; set; }

        [StringLength(8000)]
        public string Nickname { get; set; }

        [StringLength(8000)]
        public string PostalCode { get; set; }

        [StringLength(8000)]
        public string TimeZone { get; set; }

        [StringLength(8000)]
        public string RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiry { get; set; }

        [StringLength(8000)]
        public string RequestToken { get; set; }

        [StringLength(8000)]
        public string RequestTokenSecret { get; set; }

        public string Items { get; set; }

        [StringLength(8000)]
        public string AccessToken { get; set; }

        [StringLength(8000)]
        public string AccessTokenSecret { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }

        public int? RefId { get; set; }

        [StringLength(8000)]
        public string RefIdStr { get; set; }

        public string Meta { get; set; }
    }
}
