using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SplitCommon.Models;
using SplitData;

namespace SplitCommon.Services
{
    public class TransactionService
    {
        public void AddTransaction(PaymentGatewayTransaction transaction)
        {
            var db = new SplitData.SplitDataEntities();

            db.PaymentGatewayTransaction.Add(transaction);
            db.SaveChanges();
        }
    }
}
