using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace GlobalReader.Models
{
    public class HeaderModel
    {
        [JsonProperty("codigo_registro")]
        public string CodigoRegistro { get; set; }

        [JsonProperty("versao_layout")]
        public string VersaoLayout { get; set; }

        [JsonProperty("data_geracao_arquivo")]
        public DateTime DataGeracaoArquivo { get; set; }

        [JsonProperty("hora_geracao_arquivo")]
        public TimeSpan HoraGeracaoArquivo { get; set; }

        [JsonProperty("id_movimento")]
        public string IdMovimento { get; set; }

        [JsonProperty("nome_administradora")]
        //[JsonConverter(typeof(AcquirerConverter))]
        public string NomeAdministradora { get; set; }

        [JsonProperty("identificacao_remetente")]
        public string IdentificacaoRemetente { get; set; }

        [JsonProperty("identificacao_destinario")]
        public string IdentificacaoDestinario { get; set; }

        [JsonProperty("tipo_processamento")]
        public string TipoProcessamento { get; set; }

        [JsonProperty("nseq_registro")]
        public string NseqRegistro { get; set; }
    }
}
