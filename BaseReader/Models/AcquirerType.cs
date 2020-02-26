using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Models
{
    public enum AcquirerType
    {
        [Description("cielo")]
        Cielo = 1,

        [Description("getnet")]
        Getnet = 2,

        [Description("redecard")]
        Redecard = 3,

        [Description("visanet")]
        Visanet = 4,

        [Description("amex")]
        Amex = 5,

        [Description("mercadopago")]
        Mercadopago = 1006,

        [Description("paypal")]
        Paypal = 1007,

        [Description("bcash")]
        Bcash = 1008,

        [Description("elavon")]
        Elavon = 1009,

        [Description("fortbrasil")]
        Fortbrasil = 1010,

        [Description("pagseguro")]
        Pagseguro = 1011,

        [Description("stone")]
        Stone = 1012,
    }
}
