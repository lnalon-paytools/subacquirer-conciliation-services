using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("044", "Registro Débitos Pendentes", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(DebitosPendentesModel))]
    public class DebitosPendentes044 : RecordEdi
    {
        public DebitosPendentesModel Model { get; set; }

        public DebitosPendentes044()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 011, 0, string.Empty, ' ', "Número da Ordem de Débito", "numero_ordem_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 024, 008, 0, string.Empty, ' ', "Data da OD (DDMMAAAA)", "data_od_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 032, 015, 0, string.Empty, ' ', "Valor da OD", "valor_od"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 047, 002, 0, string.Empty, ' ', "Motivo do Ajuste (cód. da tabela III)", "motivo_ajuste_codigo_tabela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 049, 028, 0, string.Empty, ' ', "Motivo do Ajuste (String – tabela III)", "motivo_ajuste_string_tabela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 077, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 093, 012, 0, string.Empty, ' ', "Número do NSU (motivos 16, 18 e 23)", "numero_nsu_motivos_16_18_23"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 105, 008, 0, string.Empty, ' ', "Data do CV original da transação", "data_cv_original_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 113, 006, 0, string.Empty, ' ', "Número da autorização", "numero_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 119, 015, 0, string.Empty, ' ', "Valor da transação original","valor_transacao_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 134, 009, 0, string.Empty, ' ', "Número do RV Original", "numero_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 143, 008, 0, string.Empty, ' ', "Data RV original", "data_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 151, 009, 0, string.Empty, ' ', "Número do PV original", "numero_pv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 160, 015, 0, string.Empty, ' ', "Número de referência	da carta/fax", "numero_referencia_carta_fax"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 175, 008, 0, string.Empty, ' ', "Data da carta", "data_carta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 183, 015, 0, string.Empty, ' ', "Número do Processo de chargeback", "numero_processo_chargeback"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 198, 006, 0, string.Empty, ' ', "Mês de referência (serviços, POS, etc)", "mes_referencia_servicos_pos_etc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 204, 015, 0, string.Empty, ' ', "Valor compensado/pago", "valor_compensado_pago"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 219, 009, 0, string.Empty, ' ', "Data do Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 227, 015, 0, string.Empty, ' ', "Valor Pendente de Débito", "valor_pendente_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 242, 015, 0, string.Empty, ' ', "Número de processo de retenção", "numero_processo_retencao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 257, 002, 0, string.Empty, ' ', "Meio de compensação (código)", "meio_compensacao_codigo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 259, 028, 0, string.Empty, ' ', "Meio de compensação (String)", "meio_compensacao_string"));

            #endregion
        }
    }
}
