namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CercUrInstallments
    {
        [Key]
        public int CercUrInstallmentId { get; set; }

        public int CercUrId { get; set; }

        public int InstallmentId { get; set; }

        public virtual CercUrs CercUrs { get; set; }

        public virtual SaleInstallment SaleInstallment { get; set; }
    }
}
