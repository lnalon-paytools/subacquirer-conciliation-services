namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("clisp")]
    public partial class clisp
    {
        [Column("CNPJ/CPF")]
        [Required]
        [StringLength(255)]
        public string CNPJ_CPF { get; set; }

        [Column("Razão Social")]
        [StringLength(255)]
        public string Razão_Social { get; set; }

        [Column("Nome Fantasia")]
        [StringLength(255)]
        public string Nome_Fantasia { get; set; }

        [StringLength(255)]
        public string TELEFONE { get; set; }

        [StringLength(255)]
        public string Cep { get; set; }

        [StringLength(255)]
        public string Estado { get; set; }

        [StringLength(255)]
        public string Municipio { get; set; }

        [StringLength(255)]
        public string Bairro { get; set; }

        [StringLength(255)]
        public string ENDEREÇO { get; set; }

        [Column("E-MAIL")]
        [StringLength(255)]
        public string E_MAIL { get; set; }

        [StringLength(255)]
        public string PLANO { get; set; }

        public double? DÉBITO { get; set; }

        [Column("CRÉDITO À VISTA %")]
        public double? CRÉDITO_À_VISTA__ { get; set; }

        [Column("2x")]
        public double? C2x { get; set; }

        [Column("3x")]
        public double? C3x { get; set; }

        [Column("4x")]
        public double? C4x { get; set; }

        [Column("5x")]
        public double? C5x { get; set; }

        [Column("6x")]
        public double? C6x { get; set; }

        [Column("7x")]
        public double? C7x { get; set; }

        [Column("8x")]
        public double? C8x { get; set; }

        [Column("9x")]
        public double? C9x { get; set; }

        [Column("10x")]
        public double? C10x { get; set; }

        [Column("11x")]
        public double? C11x { get; set; }

        [Column("12x")]
        public double? C12x { get; set; }

        public double? Antecipação { get; set; }

        [Column("DESCRIÇÃO DA TARIFA (ALUGUEL, COMPRA, ETC#)")]
        [StringLength(255)]
        public string DESCRIÇÃO_DA_TARIFA__ALUGUEL__COMPRA__ETC__ { get; set; }

        [Column("SN TERMINAL")]
        [StringLength(255)]
        public string SN_TERMINAL { get; set; }

        [StringLength(255)]
        public string AGÊNCIA { get; set; }

        [StringLength(255)]
        public string CONTA { get; set; }

        [StringLength(255)]
        public string TIPO { get; set; }

        [StringLength(255)]
        public string BANCO { get; set; }

        public int ID { get; set; }
    }
}
