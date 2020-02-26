using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi.Enuns
{
    /// <summary>
    /// Indica os tipos de registro possíveis em um arquivo EDI
    /// </summary>
    public enum TypeRecordEdi
    {
        /// <summary>
        /// Indicador de registro Header
        /// </summary>
        TreHeader,

        /// <summary>
        /// Indica um registro detalhe
        /// </summary>
        TreDetalhe,

        /// <summary>
        /// Indica um registro Trailler
        /// </summary>
        TreTrailler
    }
}
