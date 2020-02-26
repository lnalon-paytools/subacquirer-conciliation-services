using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("049", "Registro Trailer do Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(DesagendamentoModel))]
    public class RegistroDesagendamento049 : RecordEdi
    {
        public DesagendamentoModel Model { get; set; }

        public RegistroDesagendamento049()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV original", "numero_pv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV original", "numero_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 015, 0, string.Empty, ' ', "Número de referência", "numero_referencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 037, 008, 0, string.Empty, ' ', "Data do crédito", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 045, 015, 0, string.Empty, ' ', "Novo valor da parcela", "novo_valor_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 060, 015, 0, string.Empty, ' ', "Valor original da parcela alterada", "valor_original_parcela_alterada"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 075, 015, 0, string.Empty, ' ', "Valor do Ajuste", "valor_do_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 090, 008, 0, string.Empty, ' ', "Data do Cancelamento", "data_cancelamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 098, 015, 0, string.Empty, ' ', "Valor do RV original", "valor_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 113, 015, 0, string.Empty, ' ', "Valor do cancelamento solicitado", "valor_cancelamento_solicitado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 128, 016, 0, string.Empty, ' ', "Número do Cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 144, 008, 0, string.Empty, ' ', "Data da transação", "data_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 152, 012, 0, string.Empty, ' ', "NSU", "nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 164, 001, 0, string.Empty, ' ', "Tipo de débito", "tipo_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 165, 002, 0, string.Empty, ' ', "Número da parcela", "numero_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 167, 001, 0, string.Empty, ' ', "Bandeira do RV de origem", "bandeira_rv_origem"));
            #endregion
        }
    }
}
