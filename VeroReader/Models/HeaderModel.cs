using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeroReader.Models
{
    public class HeaderModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("nome_arquivo")]
        public string NomeArquivo { get; set; }

        [JsonProperty("identificador_arquivo")]
        public string IdentificadorArquivo { get; set; }

        [JsonProperty("data_referencia")]
        public DateTime DataReferencia { get; set; }

        [JsonProperty("data_geracao")]
        public DateTime DataGeracao { get; set; }

        [JsonProperty("hora_geracao")]
        public string HoraGeracao { get; set; }

        [JsonProperty("origem")]
        public string Origem { get; set; }

        [JsonProperty("cnpj_conveniado")]
        public string CnpjConveniado { get; set; }

        [JsonProperty("brancos")]
        public object Brancos { get; set; }

        [JsonProperty("sequencia_registro")]
        public string SequenciaRegistro { get; set; }
    }
}
