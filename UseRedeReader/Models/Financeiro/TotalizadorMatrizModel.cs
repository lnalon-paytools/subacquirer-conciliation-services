using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class TotalizadorMatrizModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv_matriz")]
        public string numero_pv_matriz { get; set; }

        [JsonProperty("quantidade_total_resumos_matriz")]
        public string quantidade_total_resumos_matriz { get; set; }

        [JsonProperty("valor_total_creditos_normais")]
        public string valor_total_creditos_normais { get; set; }

        [JsonProperty("quantidades_creditos_antecipados")]
        public string quantidades_creditos_antecipados { get; set; }

        [JsonProperty("valor_total_antecipado")]
        public string valor_total_antecipado { get; set; }

        [JsonProperty("quantidade_ajustes_credito")]
        public string quantidade_ajustes_credito { get; set; }

        [JsonProperty("valor_total_ajustes_credito")]
        public string valor_total_ajustes_credito { get; set; }

        [JsonProperty("quantidade_ajustes_debito")]
        public string quantidade_ajustes_debito { get; set; }

        [JsonProperty("valor_total_ajustes_debito")]
        public string valor_total_ajustes_debito { get; set; }
    }
}
