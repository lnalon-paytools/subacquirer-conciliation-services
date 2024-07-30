namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("boleto_certo$")]
    public partial class boleto_certo_
    {
        public double? id { get; set; }

        public double? transaction_idw { get; set; }

        public double? transaction_timew { get; set; }

        [Column("'transaction_statew")]
        public double? C_transaction_statew { get; set; }

        [StringLength(255)]
        public string boleto_urlw { get; set; }

        public DateTime? expiration_datew { get; set; }

        public double? valorw { get; set; }

        public double? id_usuarios { get; set; }

        public double? id_pboleto { get; set; }

        public double? id_veripag { get; set; }

        [Key]
        public int idd_ { get; set; }
    }
}
