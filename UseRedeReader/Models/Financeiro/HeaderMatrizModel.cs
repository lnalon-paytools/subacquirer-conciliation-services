using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class HeaderMatrizModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv_matriz")]
        public string numero_pv_matriz { get; set; }

        [JsonProperty("nome_comercial_matriz")]
        public string nome_comercial_matriz { get; set; }
    }
}
