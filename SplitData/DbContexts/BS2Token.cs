namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BS2Token
    {
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string AccessToken { get; set; }

        [Required]
        [StringLength(100)]
        public string TokenType { get; set; }

        public int ExpiresIn { get; set; }

        [Required]
        [StringLength(100)]
        public string RefreshToken { get; set; }

        [Required]
        [StringLength(300)]
        public string Scope { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }
    }
}
