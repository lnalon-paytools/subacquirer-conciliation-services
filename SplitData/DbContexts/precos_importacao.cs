namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class precos_importacao
    {
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string AddrLine1 { get; set; }

        [StringLength(255)]
        public string AddrLine2 { get; set; }

        [StringLength(255)]
        public string City { get; set; }

        public double? TaxId { get; set; }

        [Key]
        [StringLength(255)]
        public string ClientMerchantId { get; set; }

        [StringLength(255)]
        public string taxa_antecipacao_automatica { get; set; }

        [StringLength(255)]
        public string taxa_antecipacao_pontual { get; set; }

        [StringLength(255)]
        public string CaptureMethodId { get; set; }

        [StringLength(255)]
        public string taxa_debito { get; set; }

        [StringLength(255)]
        public string taxa_final_debito { get; set; }

        [StringLength(255)]
        public string taxa_credito_avista { get; set; }

        [StringLength(255)]
        public string taxa_final_credito { get; set; }

        [StringLength(255)]
        public string taxa_credito_2a6 { get; set; }

        [StringLength(255)]
        public string taxa_final_2a6 { get; set; }

        [StringLength(255)]
        public string taxa_crdito_7a12 { get; set; }

        [StringLength(255)]
        public string taxa_final_7a12 { get; set; }
    }
}
