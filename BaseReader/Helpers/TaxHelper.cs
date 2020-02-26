using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Helpers
{
    public static class TaxHelper
    {
        public static AmountValue SearchTax(decimal grossAmount, decimal netAmount)
        {
            if (grossAmount == 0)
            {
                grossAmount = 10.00m;
            }

            //100 - ((record.data.AcquirerAmount) / parseFloat(record.data.GrossAmount) * 100)

            return new AmountValue
            {
                GrossAmount = grossAmount,
                NetAmount = netAmount,
                Tax = Math.Round(100 - ((netAmount / grossAmount) * 100), 2),
                TaxAmount = grossAmount - netAmount
            };
        }

        public static AmountValue CalculateNetAMount(decimal grossAmount, decimal tax)
        {
            return new AmountValue
            {
                GrossAmount = grossAmount,
                NetAmount = grossAmount - ((grossAmount * tax) / 100),
                Tax = tax,
                TaxAmount = Math.Round((grossAmount * tax) / 100, 2)
            };
        }

        public static AmountValue ApplyTax(decimal grossAmount, decimal tax)
        {
            return new AmountValue
            {
                GrossAmount = grossAmount,
                NetAmount = grossAmount - ((grossAmount * tax) / 100),
                Tax = tax,
                TaxAmount = Math.Round((grossAmount * tax) / 100, 2)
            };
        }
    }

    public class AmountValue
    {
        public decimal NetAmount { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal Tax { get; set; }
        public decimal TaxAmount { get; set; }
    }
}
