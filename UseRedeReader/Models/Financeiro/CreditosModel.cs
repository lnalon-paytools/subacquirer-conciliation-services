using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class CreditosModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv_centralizador")]
        public string numero_pv_centralizador { get; set; }

        [JsonProperty("numero_documento")]
        public string numero_documento { get; set; }

        [JsonProperty("data_lancamento_ddmmaaaa")]
        public string data_lancamento_ddmmaaaa { get; set; }

        [JsonProperty("valor_lancamento")]
        public string valor_lancamento { get; set; }

        [JsonProperty("c_credito")]
        public string c_credito { get; set; }

        [JsonProperty("banco")]
        public string banco { get; set; }

        [JsonProperty("agencia")]
        public string agencia { get; set; }

        [JsonProperty("conta_corrente")]
        public string conta_corrente { get; set; }

        [JsonProperty("data_movimento_ddmmaaaa")]
        public string data_movimento_ddmmaaaa { get; set; }

        [JsonProperty("numero_rv")]
        public string numero_rv { get; set; }

        [JsonProperty("data_rv_ddmmaaaa")]
        public string data_rv_ddmmaaaa { get; set; }

        [JsonProperty("bandeira")]
        public string bandeira { get; set; }

        [JsonProperty("tipo_transacao")]
        public string tipo_transacao { get; set; }

        [JsonProperty("valor_bruto_RV")]
        public string valor_bruto_RV { get; set; }

        [JsonProperty("valor_taxa_desconto")]
        public string valor_taxa_desconto { get; set; }

        [JsonProperty("numero_parcela_total")]
        public string numero_parcela_total { get; set; }

        [JsonProperty("status_credito_tabela_ii")]
        public string status_credito_tabela_ii { get; set; }

        [JsonProperty("numero_pv_original")]
        public string numero_pv_original { get; set; }
    }
}
