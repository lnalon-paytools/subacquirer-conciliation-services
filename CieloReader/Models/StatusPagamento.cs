using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Models
{
    /// <summary>
    /// Tabela III - Status do Pagamento
    /// </summary>
    public enum StatusPagamento
    {
        [Description("Identifica a captura de um lançamento (resumo de venda ou ajuste) e informa a previsão de pagamento do lançamento. A data prevista poderá ser alterada.")]
        Agendado = 00,

        [Description("Identifica que o pagamento foi realizado pelo banco domicílio na data informada.")]
        Pago= 01,

        [Description("Identifica que a ordem de pagamento foi enviada pela Cielo ao banco domicílio e que ainda não houve a confi rmação do pagamento pelo banco.")]
        EnviadoParaBanco = 02,

        [Description("Identifica que a ordem de pagamento já foi enviada pela Cielo ao banco domicílio há alguns dias e que ainda não houve a confi rmação do pagamento por parte do banco.")]
        AConfirmar = 03
    }
}
