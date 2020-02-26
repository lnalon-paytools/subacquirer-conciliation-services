using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SplitCommon.Models
{
    public class TransactionModel
    {
        public int GatewayTransactionId { get; set; }
        public string Nsu { get; set; }
        public string AcquirerNsu { get; set; }
        public decimal Value { get; set; }
        public int Parcels { get; set; }
        public string ResponseCode { get; set; }
        public string AuthorizationNumber { get; set; }
        public string Terminal { get; set; }
        public string TerminalSerialNumber { get; set; }
        public int GatewayStatusId { get; set; }
        public int PaymentGatewayId { get; set; }
        public string Acquirer { get; set; }
        public DateTime Date { get; set; }
    }
}
