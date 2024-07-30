namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Ap10BLiquidacao
    {
        public int Ap10BLiquidacaoId { get; set; }

        public int Ap10BId { get; set; }

        public int UrContasBancariasId { get; set; }

        public DateTime DataLiquidacaoEfetiva { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Ap10B Ap10B { get; set; }

        public virtual UrContasBancarias UrContasBancarias { get; set; }
    }
}
