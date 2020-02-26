using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using CieloReader.Lines;
using Newtonsoft.Json;

namespace CieloReader.Models
{
    public class ComprovanteVendaModel
    {
        public DetalheRoEdiCielo Ro { get; set; }

        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("estabalecimento_submissor")]
        [JsonConverter(typeof(AffiliationConverter))]
        public Affiliation EstabalecimentoSubmissor { get; set; }

        [JsonProperty("numero_ro")]
        public string NumeroRo { get; set; }

        [JsonProperty("numero_cartao")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel NumeroCartao { get; set; }

        [JsonProperty("data_venda_ajuste")]
        public DateTime DataVendaAjuste { get; set; }

        [JsonProperty("sinal_valor_venda")]
        public string SinalValorVenda { get; set; }

        [JsonProperty("valor_compra")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorCompra { get; set; }

        [JsonProperty("parcela")]
        [JsonConverter(typeof(ParcelConverter))]
        public int Parcela { get; set; }

        [JsonProperty("total_parcelas")]
        [JsonConverter(typeof(ParcelConverter))]
        public int TotalParcelas { get; set; }

        [JsonProperty("motivo_rejeicao")]
        public string MotivoRejeicao { get; set; }

        [JsonProperty("codigo_autorizacao")]
        public string CodigoAutorizacao { get; set; }

        [JsonProperty("tid")]
        public string Tid { get; set; }

        [JsonProperty("nsu")]
        public string Nsu { get; set; }

        [JsonProperty("valor_complementar")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorComplementar { get; set; }

        [JsonProperty("dig_cartao")]
        public string DigCartao { get; set; }

        [JsonProperty("valor_total_venda_parcelado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTotalVendaParcelado { get; set; }

        [JsonProperty("valor_proxima_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorProximaParcela { get; set; }

        [JsonProperty("numero_notal_fiscal")]
        public string NumeroNotalFiscal { get; set; }

        [JsonProperty("indicador_cartao_exterior")]
        public string IndicadorCartaoExterior { get; set; }

        [JsonProperty("numero_logico_terminal")]
        public string NumeroLogicoTerminal { get; set; }

        [JsonProperty("identificador_taxa_embarque")]
        public object IdentificadorTaxaEmbarque { get; set; }

        [JsonProperty("referencia_pedido")]
        public string ReferenciaPedido { get; set; }

        [JsonProperty("hora_transacao")]
        public TimeSpan HoraTransacao { get; set; }

        [JsonProperty("numero_unico_transacao")]
        public string NumeroUnicoTransacao { get; set; }

        [JsonProperty("indicador_cielo_premia")]
        public object IndicadorCieloPremia { get; set; }

        [JsonProperty("uso_cielo")]
        public object UsoCielo { get; set; }

        public ValorVenda ValorVenda
        {
            get
            {
                var teste = new ValorVenda();

                var amount = 0.00m;
                var testedevalor = this.ValorCompra - this.ValorProximaParcela;

                if (testedevalor > 0)
                {
                    amount += testedevalor;
                }

                var totalAmount = this.TotalParcelas != 0 ? this.ValorTotalVendaParcelado : this.ValorCompra;

                totalAmount = this.TotalParcelas == 1 ? this.ValorCompra : this.ValorTotalVendaParcelado;




                teste.ValorParcela = Convert.ToDecimal(this.SinalValorVenda + this.ValorCompra);
                teste.ValorTotal = Convert.ToDecimal(this.SinalValorVenda + totalAmount);

                teste.TaxaCobrada = (teste.ValorTotal * this.Ro.Model.TaxaComissao) / 100;
                teste.ValorTaxa = this.Ro.Model.TaxaComissao;
                teste.ValorTotalLiquido = Math.Round(teste.ValorTotal - teste.TaxaCobrada, 2);


                var teste333 = (teste.ValorTotal - teste.TaxaCobrada);


                var testeNovo = Math.Ceiling(teste333 * 100) / 100;

                return teste;
            }
        }

        public ComprovanteVendaModel()
        {

        }
    }

    public struct ValorVenda
    {
        public decimal ValorTotal;
        public decimal ValorTaxa;
        public decimal ValorParcela;
        public decimal TaxaCobrada;
        public decimal ValorTotalLiquido;
    }

    //public class DecimalConverter : JsonConverter
    //{
    //    public override bool CanConvert(Type objectType)
    //    {
    //        return objectType == typeof(KeyValuePair<string, int>);
    //    }

    //    public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
    //        JsonSerializer serializer)
    //    {
    //        var doubleValue = Convert.ChangeType(reader.Value, reader.ValueType) as double?;

    //        var decimalValue = Convert.ToDecimal(doubleValue / 100);

    //        //var teste = Math.Round(decimalValue, 2);

    //        //var testeNovo = Math.Ceiling(decimalValue * 100) / 100;

    //        var teteete = String.Format("{0:0.00}", decimalValue);

    //        var deieiee = Convert.ToDecimal(teteete);

    //        return deieiee;
    //    }

    //    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    //    {
    //        var item = (KeyValuePair<string, int>)value;
    //        writer.WriteValue(item.Value);
    //        writer.Flush();
    //    }
    //}

    /// <summary>
    /// Efetua conversão de parcelas com valor 0 para 1.
    /// </summary>
    
}
