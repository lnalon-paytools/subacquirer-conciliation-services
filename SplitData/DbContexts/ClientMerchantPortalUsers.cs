namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ClientMerchantPortalUsers
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientMerchantPortalUsers()
        {
            ClientMerchantGroupUsers = new HashSet<ClientMerchantGroupUsers>();
        }

        [Key]
        public int ClientMerchantPortalUserId { get; set; }

        [StringLength(8000)]
        public string ClientMerchantId { get; set; }

        public int? ClientMerchantPartnerId { get; set; }

        [StringLength(8000)]
        public string Name { get; set; }

        [StringLength(8000)]
        public string TaxId { get; set; }

        [StringLength(8000)]
        public string Email { get; set; }

        [StringLength(8000)]
        public string Phone { get; set; }

        [StringLength(8000)]
        public string CellPhone { get; set; }

        public DateTime? Birthday { get; set; }

        public bool? AllowExportation { get; set; }

        public bool? AllowAntecipation { get; set; }

        public bool? AllowSolicitation { get; set; }

        public bool? AllowEdition { get; set; }

        public bool? Active { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? deactivationDate { get; set; }

        [StringLength(8000)]
        public string Password { get; set; }

        [StringLength(8000)]
        public string PasswordHash { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ClientMerchantGroupUsers> ClientMerchantGroupUsers { get; set; }

        public virtual ClientMerchants ClientMerchants { get; set; }
    }
}
