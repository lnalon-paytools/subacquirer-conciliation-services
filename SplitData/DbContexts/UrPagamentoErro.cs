namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UrPagamentoErro")]
    public partial class UrPagamentoErro
    {
        public int UrPagamentoErroId { get; set; }

        public int UrPagamentosId { get; set; }

        [StringLength(255)]
        public string ErrorMessage { get; set; }

        [StringLength(255)]
        public string ErrorCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual UrPagamentos UrPagamentos { get; set; }
    }
}
