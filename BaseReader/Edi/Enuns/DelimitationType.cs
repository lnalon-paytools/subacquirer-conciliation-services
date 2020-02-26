using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi.Enuns
{
    public enum DelimitationType
    {
        /// <summary>
        /// Representa um aruqivo delimitado por ponto e virgula ";".
        /// </summary>
        Semicolon,

        /// <summary>
        /// Representa um arquivo delimitado por virgula ",".
        /// </summary>
        Comma,

        /// <summary>
        /// Representa um aruqivo delimitado por posição EDI.
        /// </summary>
        TextEdi
    }
}
