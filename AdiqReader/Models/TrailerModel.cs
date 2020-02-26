using Newtonsoft.Json;

namespace AdiqReader.Models
{
    public class TrailerModel
    {
        [JsonProperty("codigo_registro")]
        public string CodigoRegistro { get; set; }

        [JsonProperty("total_geral_registros")]
        public string TotalGeralRegistros { get; set; }

        [JsonProperty("nseq_registro")]
        public string NseqRegistro { get; set; }
    }
}
