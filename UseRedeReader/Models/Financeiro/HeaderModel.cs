using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class HeaderModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("data_emissao_ddmmaaaa")]
        public string data_emissao_ddmmaaaa { get; set; }

        [JsonProperty("rede")]
        public string rede { get; set; }

        [JsonProperty("extrato_movimentacao_financeira")]
        public string extrato_movimentacao_financeira { get; set; }

        [JsonProperty("nome_comercial_grupo_matriz")]
        public string nome_comercial_grupo_matriz { get; set; }

        [JsonProperty("sequencia_movimento")]
        public string sequencia_movimento { get; set; }

        [JsonProperty("numero_pv_grupo_matriz")]
        public string numero_pv_grupo_matriz { get; set; }

        [JsonProperty("tipo_processamento")]
        public string tipo_processamento { get; set; }

        [JsonProperty("versao_arquivo")]
        public string versao_arquivo { get; set; }
    }
}
