using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class DesagendamentoModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv_original")]
        public string numero_pv_original { get; set; }

        [JsonProperty("numero_rv_original")]
        public string numero_rv_original { get; set; }

        [JsonProperty("numero_referencia")]
        public string numero_referencia { get; set; }

        [JsonProperty("data_credito")]
        public string data_credito { get; set; }

        [JsonProperty("novo_valor_parcela")]
        public string novo_valor_parcela { get; set; }

        [JsonProperty("valor_original_parcela_alterada")]
        public string valor_original_parcela_alterada { get; set; }

        [JsonProperty("valor_do_ajuste")]
        public string valor_do_ajuste { get; set; }

        [JsonProperty("data_cancelamento")]
        public string data_cancelamento { get; set; }

        [JsonProperty("valor_rv_original")]
        public string valor_rv_original { get; set; }

        [JsonProperty("valor_cancelamento_solicitado")]
        public string valor_cancelamento_solicitado { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("data_transacao")]
        public string data_transacao { get; set; }

        [JsonProperty("nsu")]
        public string nsu { get; set; }

        [JsonProperty("tipo_debito")]
        public string tipo_debito { get; set; }

        [JsonProperty("numero_parcela")]
        public string numero_parcela { get; set; }

        [JsonProperty("bandeira_rv_origem")]
        public string bandeira_rv_origem { get; set; }
    }
}
