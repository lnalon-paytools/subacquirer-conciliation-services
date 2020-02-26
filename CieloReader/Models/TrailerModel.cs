using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CieloReader.Models
{
    public class TrailerModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("total_registros")]
        public int TotalRegistros { get; set; }

        [JsonProperty("uso_cielo")]
        public string UsoCielo { get; set; }
    }
}
