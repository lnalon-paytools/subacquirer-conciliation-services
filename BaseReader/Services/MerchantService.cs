using BaseReader;
using BaseReader.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Services
{
    public class MerchantService : BaseService
    {
        //public Establishment GetMerchantByEstablishment(string Establishment)
        //{
        //    return db.Establishment.Where(e => e.Code == Establishment).FirstOrDefault();
        //}

        public string GetMerchant(string merchantid)
        {
            return "";
        }

        //public AffiliationTaxes GetAffiliationTax(int affiliationId, int brandId, string companyId, int installmentStart, int installmentEnd)
        //{
        //    var tax = Db.AffiliationTaxes.FirstOrDefault(t =>t.AffiliationId == affiliationId && t.BrandId == brandId && t.CompanyId == companyId && (installmentStart >= t.TransactionProfile.InstallmentStart && installmentEnd <= t.TransactionProfile.InstallmentEnd));

        //    return tax;
        //}
    }
}
