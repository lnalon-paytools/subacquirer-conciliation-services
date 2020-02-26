using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class TrailerModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("quantidade_matrizes_arquivo")]
        public string quantidade_matrizes_arquivo { get; set; }

        [JsonProperty("quantidade_registros_arquivo")]
        public string quantidade_registros_arquivo { get; set; }

        [JsonProperty("numero_pv_grupo")]
        public string numero_pv_grupo { get; set; }

        [JsonProperty("quantidade_total_resumos_grupo")]
        public string quantidade_total_resumos_grupo { get; set; }

        [JsonProperty("valor_total_creditos_normais")]
        public string valor_total_creditos_normais { get; set; }

        [JsonProperty("quantidade_creditos_antecipados")]
        public string quantidade_creditos_antecipados { get; set; }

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
