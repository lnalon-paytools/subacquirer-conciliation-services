namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Plan1$")]
    public partial class Plan1_
    {
        [StringLength(255)]
        public string TIPO_EC { get; set; }

        [StringLength(255)]
        public string RAZAO_SOCIAL { get; set; }

        [StringLength(255)]
        public string NOME { get; set; }

        [StringLength(255)]
        public string CNPJ { get; set; }

        [StringLength(255)]
        public string INSCRICAO_ESTADUAL { get; set; }

        [StringLength(255)]
        public string INSCRIÇÃO_MUNICIPAL { get; set; }

        [StringLength(255)]
        public string RG { get; set; }

        [StringLength(255)]
        public string ANDROID_DIGITADO { get; set; }

        [StringLength(255)]
        public string ANDROID_CHIP_PIN { get; set; }

        [StringLength(255)]
        public string ECOMMERCE { get; set; }

        [StringLength(255)]
        public string LINK { get; set; }

        public double? MARKTPLACE { get; set; }

        public double? PDV { get; set; }

        [StringLength(255)]
        public string POS { get; set; }

        [StringLength(255)]
        public string CONTATO { get; set; }

        public double? ID { get; set; }

        public double? CONTRATO { get; set; }

        public double? DEBITO { get; set; }

        public double? CREDITO { get; set; }

        public double? CRED_2A6 { get; set; }

        public double? CRED_7A12 { get; set; }

        [Column(TypeName = "money")]
        public decimal? ALUGUEL { get; set; }

        [Column(TypeName = "money")]
        public decimal? INSTALAÇÃO { get; set; }

        public double? DEBITO_2 { get; set; }

        public double? CREDITO_2 { get; set; }

        public double? CRED2_2A6 { get; set; }

        public double? CRED2_7A12 { get; set; }

        [Column("R$ <30 BOLETOS")]
        public double? R___30_BOLETOS { get; set; }

        [Column("R$ > 30 BOLETOS")]
        public double? R____30_BOLETOS { get; set; }

        [Column("Taxa ADM")]
        public double? Taxa_ADM { get; set; }

        [Column("R$/< 30 transações", TypeName = "money")]
        public decimal? R____30_transações { get; set; }

        [Column("R$/ > 30 transações", TypeName = "money")]
        public decimal? R_____30_transações { get; set; }

        [Column("< 30 transações", TypeName = "money")]
        public decimal? C__30_transações { get; set; }

        [Column("> 30 transações", TypeName = "money")]
        public decimal? C__30_transações1 { get; set; }

        [Column("R$ por transação")]
        public double? R__por_transação { get; set; }

        [StringLength(255)]
        public string ANTECIPAÇÃO { get; set; }

        [Column("1")]
        public double? C1 { get; set; }

        [Column("2")]
        public double? C2 { get; set; }

        [Column("3")]
        [StringLength(255)]
        public string C3 { get; set; }

        [Column("4")]
        [StringLength(255)]
        public string C4 { get; set; }

        [Column("5")]
        [StringLength(255)]
        public string C5 { get; set; }

        [Column("6")]
        public double? C6 { get; set; }

        [Column("7")]
        public double? C7 { get; set; }

        [Column("8")]
        public double? C8 { get; set; }

        [Column("9")]
        public double? C9 { get; set; }

        [Column("10")]
        public double? C10 { get; set; }

        [Column("11")]
        public double? C11 { get; set; }

        [Column("12")]
        public double? C12 { get; set; }

        public double? Quant { get; set; }

        [StringLength(255)]
        public string EMAIL { get; set; }

        [StringLength(255)]
        public string CELULAR { get; set; }

        [StringLength(255)]
        public string TELEFONE { get; set; }

        [StringLength(255)]
        public string LOGRADOURO { get; set; }

        public double? NUMERO { get; set; }

        [StringLength(255)]
        public string CEP { get; set; }

        [StringLength(255)]
        public string BAIRRO { get; set; }

        [StringLength(255)]
        public string COMPLEMENTO { get; set; }

        [StringLength(255)]
        public string CIDADE { get; set; }

        [StringLength(255)]
        public string UF { get; set; }

        [Column(TypeName = "money")]
        public decimal? DOC { get; set; }

        [StringLength(255)]
        public string BANCO { get; set; }

        public double? AG { get; set; }

        [StringLength(255)]
        public string CC { get; set; }

        public DateTime? DATA_CAD { get; set; }

        [StringLength(255)]
        public string RECEBIMENTO { get; set; }

        [StringLength(255)]
        public string STATUS { get; set; }

        public double? ID_TERMINAL_1 { get; set; }

        [StringLength(255)]
        public string TERMINAL_1 { get; set; }

        public double? ID_TERMINAL_2 { get; set; }

        [StringLength(255)]
        public string TERMINAL_2 { get; set; }

        [StringLength(255)]
        public string ID_TERMINAL_3 { get; set; }

        [StringLength(255)]
        public string TERMINAL_3 { get; set; }

        [StringLength(255)]
        public string F73 { get; set; }

        [StringLength(255)]
        public string F74 { get; set; }

        [Key]
        public int idVp { get; set; }
    }
}
