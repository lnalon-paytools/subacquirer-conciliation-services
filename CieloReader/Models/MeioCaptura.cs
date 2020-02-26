using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Models
{
    /// <summary>
    /// Tabela VII - Meio de Captura
    /// </summary>
    public enum MeioCaptura
    {
        [Description("Point of Sale")]
        Pos = 01,

        [Description("Ponto de Venda ou TEF (Transferência Eletrônica de Fundos)")]
        Pdv = 02,

        [Description("Comércio Eletrônico")]
        ECommerce = 03,

        [Description("Troca Eletrônica de Dados ")]
        Edi = 04,

        [Description("Empresa Capturadora")]
        Adpbsp = 05,

        [Description("Manual")]
        Manual = 06,

        [Description("URACVA")]
        Uracva = 07,

        [Description("Mobile")]
        Mobile = 08,

        [Description("Moedeiro eletrônico em rede")]
        MoedeiroEletrônicoEmRede = 09,
    }
}
