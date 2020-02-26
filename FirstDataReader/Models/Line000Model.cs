using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 000 – Header do arquivo Identifica o tipo de arquivo e o nome do estabelecimento.
    /// </summary>
    public class Line000Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("data_processamento")]
        public DateTime DataProcessamento { get; set; }

        [JsonProperty("nome_adquirente")]
        public string NomeAdquirente { get; set; }

        [JsonProperty("tipo_arquivo")]
        public string TipoArquivo { get; set; }

        [JsonProperty("numero_arquivo")]
        public int NumeroArquivo { get; set; }

        [JsonProperty("codigo_cliente")]
        [JsonConverter(typeof(AffiliationConverter))]
        public Affiliation CodigoCliente { get; set; }

        [JsonProperty("codigo_afiliacao")]
        public string CodigoAfiliacao { get; set; }

        [JsonProperty("nome_cliente")]
        public string NomeCliente { get; set; }

        [JsonProperty("tipo_processamento")]
        public string TipoProcessamento { get; set; }

        [JsonProperty("layout_arquivo")]
        public string LayoutArquivo { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
