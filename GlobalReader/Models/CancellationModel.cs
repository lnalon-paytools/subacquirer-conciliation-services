using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GlobalReader.Models
{
    public class CancellationModel
    {
        [JsonProperty("codigo_registro")]
        public string CodigoRegistro { get; set; }

        [JsonProperty("identificacao_loja")]
        public string IdentificacaoLoja { get; set; }

        [JsonProperty("nsu_host_transacao_original")]
        public string NsuHostTransacaoOriginal { get; set; }

        [JsonProperty("data_transacao_original")]
        public DateTime DataTransacaoOriginal { get; set; }

        [JsonProperty("numero_parcela")]
        public string NumeroParcela { get; set; }

        [JsonProperty("nsu_host_transacao")]
        public string NsuHostTransacao { get; set; }

        [JsonProperty("data_transacao")]
        public DateTime DataTransacao { get; set; }

        [JsonProperty("horario_transacao")]
        public TimeSpan HorarioTransacao { get; set; }

        [JsonProperty("meio_captura")]
        public string MeioCaptura { get; set; }

        [JsonProperty("codigo_pedido")]
        public string CodigoPedido { get; set; }

        [JsonProperty("nseq")]
        public string Nseq { get; set; }
    }
}
