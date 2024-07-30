namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class importacao_antecipação
    {
        [Key]
        public double Cod { get; set; }

        [StringLength(255)]
        public string Nome { get; set; }

        [StringLength(255)]
        public string Endereço { get; set; }

        [StringLength(255)]
        public string Cidade { get; set; }

        [StringLength(255)]
        public string Telefone { get; set; }

        [StringLength(255)]
        public string Imagem { get; set; }

        [StringLength(255)]
        public string Descricao { get; set; }

        public double? Rating { get; set; }

        [StringLength(255)]
        public string Ativo { get; set; }

        [StringLength(255)]
        public string Latitude { get; set; }

        [StringLength(255)]
        public string Longitude { get; set; }

        [StringLength(255)]
        public string Categoria { get; set; }

        [StringLength(255)]
        public string Estado { get; set; }

        [StringLength(255)]
        public string Pais { get; set; }

        [StringLength(255)]
        public string Cep { get; set; }

        [Column("Cnpj Cpf")]
        public double? Cnpj_Cpf { get; set; }

        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(255)]
        public string Celular { get; set; }

        [Column("Mostrar App")]
        [StringLength(255)]
        public string Mostrar_App { get; set; }

        [Column("Pagamento Automatico")]
        [StringLength(255)]
        public string Pagamento_Automatico { get; set; }

        [Column("Permite Antecipar")]
        [StringLength(255)]
        public string Permite_Antecipar { get; set; }

        [Column("Data caadstro")]
        [StringLength(255)]
        public string Data_caadstro { get; set; }

        [Column("Razao Social")]
        [StringLength(255)]
        public string Razao_Social { get; set; }

        [Column("Tipo Empresa")]
        [StringLength(255)]
        public string Tipo_Empresa { get; set; }

        [StringLength(255)]
        public string Bairro { get; set; }

        [StringLength(255)]
        public string NUmero { get; set; }

        [Column("Nome na Fatura")]
        [StringLength(255)]
        public string Nome_na_Fatura { get; set; }

        [StringLength(255)]
        public string Mcc { get; set; }

        [StringLength(255)]
        public string F29 { get; set; }

        [Column("Antecipação automática")]
        [StringLength(255)]
        public string Antecipação_automática { get; set; }
    }
}
