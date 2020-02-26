using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Serializers;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 027 - Pagamentos e Valores Suspensos Pagamentos e Valores Suspensos que estão suspensos (refere-se às vendas de Débito e Crédito).
    /// </summary>
    public class Line027Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public double CodigoCliente { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public double NumeroResumoVenda { get; set; }

        [JsonProperty("qtde_comprovantes")]
        public int QtdeComprovantes { get; set; }

        [JsonProperty("tipo_venda")]
        public string TipoVenda { get; set; }

        [JsonProperty("data_resumo_venda")]
        public DateTime DataResumoVenda { get; set; }

        [JsonProperty("valor_pagamento_suspenso")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPagamentoSuspenso { get; set; }

        [JsonProperty("data_pagamento_original")]
        public DateTime DataPagamentoOriginal { get; set; }

        [JsonProperty("data_suspensao")]
        public DateTime DataSuspensao { get; set; }

        [JsonProperty("parcela_resumo_venda")]
        public string ParcelaResumoVenda { get; set; }

        [JsonProperty("total_parcelas_resumo_vendas")]
        public int TotalParcelasResumoVendas { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
