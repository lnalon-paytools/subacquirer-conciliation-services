using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSurfReader.Models
{
    public class Transaco
    {

        [JsonProperty("codSit")]
        public int codSit { get; set; }

        [JsonProperty("dataTrn")]
        public string dataTrn { get; set; }

        [JsonProperty("nsuSitef")]
        public string nsuSitef { get; set; }

        [JsonProperty("codLojaSitef")]
        public string codLojaSitef { get; set; }

        [JsonProperty("codLojaTronco")]
        public string codLojaTronco { get; set; }

        [JsonProperty("horaTrn")]
        public string horaTrn { get; set; }

        [JsonProperty("valor")]
        public string valor { get; set; }

        [JsonProperty("tipo")]
        public string tipo { get; set; }

        [JsonProperty("codResp")]
        public string codResp { get; set; }

        [JsonProperty("estado")]
        public string estado { get; set; }

        [JsonProperty("codAutorizacao")]
        public string codAutorizacao { get; set; }

        [JsonProperty("cupomFiscal")]
        public string cupomFiscal { get; set; }

        [JsonProperty("produto")]
        public string produto { get; set; }

        [JsonProperty("infoTransacao")]
        public string infoTransacao { get; set; }

        [JsonProperty("documento")]
        public string documento { get; set; }

        [JsonProperty("numParcelas")]
        public string numParcelas { get; set; }

        [JsonProperty("numPdv")]
        public string numPdv { get; set; }

        [JsonProperty("nsuHost")]
        public string nsuHost { get; set; }

        [JsonProperty("modoEntrada")]
        public string modoEntrada { get; set; }

        [JsonProperty("codEstabelecimento")]
        public string codEstabelecimento { get; set; }

        [JsonProperty("cnpj")]
        public string cnpj { get; set; }

        [JsonProperty("descrRede")]
        public string descrRede { get; set; }

        [JsonProperty("id_cliente")]
        public string idCliente { get; set; }

        [JsonProperty("docCancel")]
        public string NsuHostOriginal { get; set; }

        
    }

    public class ResulModel
    {

        [JsonProperty("transacoes")]
        public IList<Transaco> transacoes { get; set; }

        [JsonProperty("status")]
        public string status { get; set; }
    }
}
