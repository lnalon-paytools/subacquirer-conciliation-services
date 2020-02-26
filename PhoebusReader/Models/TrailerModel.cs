using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PhoebusReader.Models
{
    public class TrailerModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }
    }
}
