using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class TotalizadorCreditosModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("brancos")]
        public object brancos { get; set; }

        [JsonProperty("data_credito")]
        public string data_credito { get; set; }

        [JsonProperty("valor_credito")]
        public string valor_credito { get; set; }

        [JsonProperty("bancos")]
        public object bancos { get; set; }

        [JsonProperty("numero_banco")]
        public string numero_banco { get; set; }

        [JsonProperty("numero_agencia")]
        public string numero_agencia { get; set; }

        [JsonProperty("numero_conta_corrente")]
        public string numero_conta_corrente { get; set; }

        [JsonProperty("data_geração_arquivo")]
        public string data_geração_arquivo { get; set; }

        [JsonProperty("data_credito_antecipado")]
        public string data_credito_antecipado { get; set; }

        [JsonProperty("valor_total_creditos_antecipados")]
        public string valor_total_creditos_antecipados { get; set; }
    }
}
