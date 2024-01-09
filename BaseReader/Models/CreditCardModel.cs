using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using BaseReader.Data.Models;

namespace BaseReader.Models
{
    public class CreditCardModel
    {
        public Context.Bin Bin { get; set; }
        public string Number { get; set; }
    }
}
