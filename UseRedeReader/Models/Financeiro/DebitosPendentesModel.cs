using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class DebitosPendentesModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("numero_ordem_debito")]
        public string numero_ordem_debito { get; set; }

        [JsonProperty("data_od_ddmmaaaa")]
        public string data_od_ddmmaaaa { get; set; }

        [JsonProperty("valor_od")]
        public string valor_od { get; set; }

        [JsonProperty("motivo_ajuste_codigo_tabela")]
        public string motivo_ajuste_codigo_tabela { get; set; }

        [JsonProperty("motivo_ajuste_string_tabela")]
        public string motivo_ajuste_string_tabela { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("numero_nsu_motivos_16_18_23")]
        public string numero_nsu_motivos_16_18_23 { get; set; }

        [JsonProperty("data_cv_original_transacao")]
        public string data_cv_original_transacao { get; set; }

        [JsonProperty("numero_autorizacao")]
        public string numero_autorizacao { get; set; }

        [JsonProperty("valor_transacao_original")]
        public string valor_transacao_original { get; set; }

        [JsonProperty("numero_rv_original")]
        public string numero_rv_original { get; set; }

        [JsonProperty("data_rv_original")]
        public string data_rv_original { get; set; }

        [JsonProperty("numero_pv_original")]
        public string numero_pv_original { get; set; }

        [JsonProperty("numero_referencia_carta_fax")]
        public string numero_referencia_carta_fax { get; set; }

        [JsonProperty("data_carta")]
        public string data_carta { get; set; }

        [JsonProperty("numero_processo_chargeback")]
        public string numero_processo_chargeback { get; set; }

        [JsonProperty("mes_referencia_servicos_pos_etc")]
        public string mes_referencia_servicos_pos_etc { get; set; }

        [JsonProperty("valor_compensado_pago")]
        public string valor_compensado_pago { get; set; }

        [JsonProperty("data_pagamento")]
        public string data_pagamento { get; set; }

        [JsonProperty("valor_pendente_debito")]
        public string valor_pendente_debito { get; set; }

        [JsonProperty("numero_processo_retencao")]
        public object numero_processo_retencao { get; set; }

        [JsonProperty("meio_compensacao_codigo")]
        public string meio_compensacao_codigo { get; set; }

        [JsonProperty("meio_compensacao_string")]
        public object meio_compensacao_string { get; set; }
    }
}
