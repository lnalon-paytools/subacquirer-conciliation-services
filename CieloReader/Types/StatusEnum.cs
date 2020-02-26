using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Types
{
    public enum StatusEnum
    {
        Agendado = 1,
        Pago = 2,
        Cancelado = 4,
        Antecipado = 5,
        Charcgeback = 6
    }
}
