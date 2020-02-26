using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Models
{
    /// <summary>
    /// Tabela II - Tipo de transação
    /// </summary>
    public enum TipoTransação
    {
        Venda = 01,
        AjusteCredito = 02,
        AjusteDebito = 03,
        PacoteCielo = 04,
        Reagendamento = 05
    }
}
