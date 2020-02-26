using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class SerasaModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("quantidade_consultas_realizadas_periodo")]
        public string quantidade_consultas_realizadas_periodo { get; set; }

        [JsonProperty("valor_total_consultas_periodo")]
        public string valor_total_consultas_periodo { get; set; }

        [JsonProperty("inicio_periodo_consulta_ddmmaaaa")]
        public string inicio_periodo_consulta_ddmmaaaa { get; set; }

        [JsonProperty("fim_periodo_consulta_ddmmaaaa")]
        public string fim_periodo_consulta_ddmmaaaa { get; set; }

        [JsonProperty("valor_consulta_deste_periodo")]
        public string valor_consulta_deste_periodo { get; set; }
    }
}
