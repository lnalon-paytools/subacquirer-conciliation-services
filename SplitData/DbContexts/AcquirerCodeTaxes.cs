namespace SplitData.DbContexts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AcquirerCodeTaxes
    {
        public int AcquirerCodeTaxesId { get; set; }

        public int AcquirerCodeId { get; set; }

        public decimal? Tax { get; set; }

        public int BrandId { get; set; }

        public int ProfileId { get; set; }

        public int? InstalmentStart { get; set; }

        public int? InstalmentEnd { get; set; }

        public int? SaleTypeId { get; set; }

        public virtual AcquirerCode AcquirerCode { get; set; }

        public virtual Brand Brand { get; set; }

        public virtual TransactionProfile TransactionProfile { get; set; }
    }
}
