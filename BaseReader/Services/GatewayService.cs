using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Services
{
    public class GatewayService : BaseService
    {
        public List<Context.AfiliationGateway> GetTokenByGatewayId(int gatewayId)
        {
            var tokens = Db.AfiliationGateway.Where(p => p.PaymentGatewayid == gatewayId && p.Active==true).ToList();

            return tokens;
        }
    }
}
