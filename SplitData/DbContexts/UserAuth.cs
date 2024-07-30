namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserAuth")]
    public partial class UserAuth
    {
        public int Id { get; set; }

        [StringLength(8000)]
        public string UserName { get; set; }

        [StringLength(8000)]
        public string Email { get; set; }

        [StringLength(8000)]
        public string PrimaryEmail { get; set; }

        [StringLength(8000)]
        public string PhoneNumber { get; set; }

        [StringLength(8000)]
        public string FirstName { get; set; }

        [StringLength(8000)]
        public string LastName { get; set; }

        [StringLength(8000)]
        public string DisplayName { get; set; }

        [StringLength(8000)]
        public string Company { get; set; }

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
        public string FullName { get; set; }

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
        public string Salt { get; set; }

        [StringLength(8000)]
        public string PasswordHash { get; set; }

        [StringLength(8000)]
        public string DigestHa1Hash { get; set; }

        public string Roles { get; set; }

        public string Permissions { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }

        public int InvalidLoginAttempts { get; set; }

        public DateTime? LastLoginAttempt { get; set; }

        public DateTime? LockedDate { get; set; }

        [StringLength(8000)]
        public string RecoveryToken { get; set; }

        public int? RefId { get; set; }

        [StringLength(8000)]
        public string RefIdStr { get; set; }

        public string Meta { get; set; }

        public Guid? PermissionGroupId { get; set; }
    }
}
