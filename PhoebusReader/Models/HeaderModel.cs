using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PhoebusReader.Models
{
    public class HeaderModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("tipo_arquivo")]
        public string TipoArquivo { get; set; }

        [JsonProperty("versao_layout")]
        public string VersaoLayout { get; set; }

        [JsonProperty("facilitador")]
        public string Facilitador { get; set; }

        [JsonProperty("data_movimento")]
        public string DataMovimento { get; set; }
    }
}
