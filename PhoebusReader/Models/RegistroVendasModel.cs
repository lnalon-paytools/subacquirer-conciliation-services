using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace PhoebusReader.Models
{
    public class RegistroVendasModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("nsq_registro")]
        public string NsqRegistro { get; set; }

        [JsonProperty("n_logico_terminal")]
        public string NLogicoTerminal { get; set; }

        [JsonProperty("data_inicio_transacao")]
        public string DataInicioTransacao { get; set; }

        [JsonProperty("data_conclusao_transacao")]
        public string DataConclusaoTransacao { get; set; }

        [JsonProperty("data_conhecimento_transacao")]
        public string DataConhecimentoTransacao { get; set; }

        [JsonProperty("identificacao_lojista")]
        public string IdentificacaoLojista { get; set; }

        [JsonProperty("ramo_atividade")]
        public string RamoAtividade { get; set; }

        [JsonProperty("tipo_pessoa")]
        public string TipoPessoa { get; set; }

        [JsonProperty("cpnf_cpnj")]
        public string CpnfCpnj { get; set; }

        [JsonProperty("numero_transacao_play_store")]
        public string NumeroTransacaoPlayStore { get; set; }

        [JsonProperty("tipo_transacao")]
        public string TipoTransacao { get; set; }

        [JsonProperty("descricao_tipo_transacao")]
        public string DescricaoTipoTransacao { get; set; }

        [JsonProperty("situacao_transacao")]
        public string SituacaoTransacao { get; set; }

        [JsonProperty("versao_client")]
        public string VersaoClient { get; set; }

        [JsonProperty("versao_server")]
        public string VersaoServer { get; set; }

        [JsonProperty("procedimento_resolucao_manual")]
        public object ProcedimentoResolucaoManual { get; set; }

        [JsonProperty("valor_transacao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTransacao { get; set; }

        [JsonProperty("cod_retorno_autorizador")]
        public string CodRetornoAutorizador { get; set; }

        [JsonProperty("msg_erro_autorizador")]
        public object MsgErroAutorizador { get; set; }

        [JsonProperty("cod_autorizacao")]
        public string CodAutorizacao { get; set; }

        [JsonProperty("identificacao_transacao")]
        public string IdentificacaoTransacao { get; set; }

        [JsonProperty("tempo_resposta_autorizador")]
        public object TempoRespostaAutorizador { get; set; }

        [JsonProperty("houve_erro_comunicacao")]
        public string HouveErroComunicacao { get; set; }

        [JsonProperty("cod_retorno_autorizador_desfazimento")]
        public object CodRetornoAutorizadorDesfazimento { get; set; }

        [JsonProperty("msg_erro_autorizador_desfazimento")]
        public object MsgErroAutorizadorDesfazimento { get; set; }

        [JsonProperty("cod_retorno_autorizacao_desfazimento")]
        public object CodRetornoAutorizacaoDesfazimento { get; set; }

        [JsonProperty("tempo_resposta_autirizador")]
        public object TempoRespostaAutirizador { get; set; }

        [JsonProperty("numero_identificador_transacao_ori")]
        public object NumeroIdentificadorTransacaoOri { get; set; }

        [JsonProperty("data_inicio_transacao_original")]
        public object DataInicioTransacaoOriginal { get; set; }

        [JsonProperty("tipo_terminal")]
        public string TipoTerminal { get; set; }

        [JsonProperty("fabricante")]
        public string Fabricante { get; set; }

        [JsonProperty("modelo_terminal")]
        public string ModeloTerminal { get; set; }

        [JsonProperty("numero_serie_terminal_fisico")]
        public string NumeroSerieTerminalFisico { get; set; }

        [JsonProperty("numero_serie")]
        public string NumeroSerie { get; set; }

        [JsonProperty("nome_adquirente")]
        [JsonConverter(typeof(AcquirerConverter))]
        public Acquirer	 NomeAdquirente { get; set; }

        [JsonProperty("nome_bandeira")]
        [JsonConverter(typeof(BrandConverterGateway))]
        public Brand NomeBandeira { get; set; }

        [JsonProperty("identificador_lojista_adquirente")]
        public string IdentificadorLojistaAdquirente { get; set; }

        [JsonProperty("stone_code")]
        public string StoneCode { get; set; }

        [JsonProperty("identificador_terminal_adquirente")]
        public object IdentificadorTerminalAdquirente { get; set; }

        [JsonProperty("forma_entrada_cartao")]
        public string FormaEntradaCartao { get; set; }

        [JsonProperty("captura_senha")]
        public string CapturaSenha { get; set; }

        [JsonProperty("fallback")]
        public string Fallback { get; set; }

        [JsonProperty("n_cartao_mascarado")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel NCartaoMascarado { get; set; }

        [JsonProperty("aid_cartao")]
        public string AidCartao { get; set; }

        [JsonProperty("qtd_parcelas")]
        [JsonConverter(typeof(ParcelConverter))]
        public int QtdParcelas { get; set; }

        [JsonProperty("origem_transcao")]
        public string OrigemTranscao { get; set; }
    }
}
