using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace CieloReader.Models
{
    public class HeaderModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("estabelecimento_matriz")]
        [JsonConverter(typeof(AffiliationConverter))]
        public Affiliation EstabelecimentoMatriz { get; set; }

        [JsonProperty("data_processamento")]
        public DateTime DataProcessamento { get; set; }

        [JsonProperty("periodo_inicial")]
        public DateTime PeriodoInicial { get; set; }

        [JsonProperty("periodo_final")]
        public DateTime PeriodoFinal { get; set; }

        [JsonProperty("sequencia")]
        public int Sequencia { get; set; }

        [JsonProperty("empresa_adquirente")]
        [JsonConverter(typeof(AcquirerConverter))]
        public Acquirers EmpresaAdquirente { get; set; }

        [JsonProperty("opcao_extrato")]
        public string OpcaoExtrato { get; set; }

        [JsonProperty("van")]
        public string Van { get; set; }

        [JsonProperty("caixa_postal")]
        public string CaixaPostal { get; set; }

        [JsonProperty("versao_layout")]
        public string VersaoLayout { get; set; }
    }
}
