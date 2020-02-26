using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;

namespace BaseReader.Services
{
    public class SaleService : BaseService
    {
        public void SaveSales(List<Sale> sales)
        {

        }

        //public ProductType GetProduct(int acquirerId, string productCode)
        //{
        //    var productType = Db.ProductType.FirstOrDefault(c => c.AcquirerProductType.Any(a => a.Code == productCode && a.AcquirerId == acquirerId));

        //    return productType;
        //}
    }
}
