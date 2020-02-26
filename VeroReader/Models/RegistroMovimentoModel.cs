using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;

namespace VeroReader.Models
{
    public class RegistroMovimentoModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("cnpj_estabelecimento")]
        public string CnpjEstabelecimento { get; set; }

        [JsonProperty("rede")]
        public string Rede { get; set; }

        [JsonProperty("estabelecimento")]
        public string Estabelecimento { get; set; }

        [JsonProperty("terminal")]
        public string Terminal { get; set; }

        [JsonProperty("data_movimento")]
        public DateTime DataMovimento { get; set; }

        [JsonProperty("nsu_movimento")]
        public string NsuMovimento { get; set; }

        [JsonProperty("parcela")]
        public string Parcela { get; set; }

        [JsonProperty("quantidade_parcelas")]
        public int QuantidadeParcelas { get; set; }

        [JsonProperty("hora_movimento")]
        public string HoraMovimento { get; set; }

        [JsonProperty("data_origem")]
        public DateTime DataOrigem { get; set; }

        [JsonProperty("hora_origem")]
        public DateTime HoraOrigem { get; set; }

        [JsonProperty("nsu_origem")]
        public string NsuOrigem { get; set; }

        [JsonProperty("codigo_mensagem")]
        public string CodigoMensagem { get; set; }

        [JsonProperty("codigo_processamento")]
        public string CodigoProcessamento { get; set; }

        [JsonProperty("servico")]
        public string Servico { get; set; }

        [JsonProperty("situacao")]
        public string Situacao { get; set; }

        [JsonProperty("valor")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal Valor { get; set; }

        [JsonProperty("valor_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorParcela { get; set; }

        [JsonProperty("data_credito")]
        public DateTime DataCredito { get; set; }

        [JsonProperty("tarifa_administrativa_fixa")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TarifaAdministrativaFixa { get; set; }

        [JsonProperty("taxa_administrativa")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TaxaAdministrativa { get; set; }

        [JsonProperty("tarifa_administrativa_cobrada")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TarifaAdministrativaCobrada { get; set; }

        [JsonProperty("tarifa_comunicacao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TarifaComunicacao { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquido { get; set; }

        [JsonProperty("prazo")]
        public string Prazo { get; set; }

        [JsonProperty("prazo_ultima_parcela")]
        public string PrazoUltimaParcela { get; set; }

        [JsonProperty("data_confirmacao")]
        public DateTime DataConfirmacao { get; set; }

        [JsonProperty("hora_confirmacao")]
        public string HoraConfirmacao { get; set; }

        [JsonProperty("id_pedido_b2b")]
        public string IdPedidoB2B { get; set; }

        [JsonProperty("cnpj_cpf")]
        public string CnpjCpf { get; set; }

        [JsonProperty("nsu_formato_antigo")]
        public string NsuFormatoAntigo { get; set; }

        [JsonProperty("rede_estabelecimento")]
        public string RedeEstabelecimento { get; set; }

        [JsonProperty("rede_propria")]
        public string RedePropria { get; set; }

        [JsonProperty("bandeira")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand Bandeira { get; set; }

        [JsonProperty("bin")]
        public string Bin { get; set; }

        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("reserva")]
        public string Reserva { get; set; }

        [JsonProperty("sequencaia_registro")]
        public string SequencaiaRegistro { get; set; }
    }
}
