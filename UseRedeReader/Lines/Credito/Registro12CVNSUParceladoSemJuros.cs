using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("012", "Registro CV/NSU Parcelado s/ Juros", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(CVNsuParceladoSemJurosModel))]
    public class CVnsuParcelado012 : RecordEdi
    {
        public CVNsuParceladoSemJurosModel Model { get; set; }

        public CVnsuParcelado012()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV", "numero_rv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 022, 008, 0, string.Empty, ' ', "Data do CV/NSU (DDMMAAAA)", "data_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Zeros", "zeros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 038, 015, 0, string.Empty, ' ', "Valor do CV/NSU", "valor_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 053, 015, 0, string.Empty, ' ', "Valor da gorjeta", "valor_gorjeta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 068, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 084, 003, 0, string.Empty, ' ', "Status do CV/NSU (1)", "status_cv_nsu_1"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 087, 002, 0, string.Empty, ' ', "Número de parcelas", "numero_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 089, 012, 0, string.Empty, ' ', "Número do CV/NSU", "numero_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 101, 013, 0, string.Empty, ' ', "Número de referência", "numero_referencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 114, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 129, 006, 0, string.Empty, ' ', "Número autorização", "numero_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 135, 006, 0, string.Empty, ' ', "Hora da transação", "hora_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 141, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 157, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 173, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 189, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 205, 001, 0, string.Empty, ' ', "Tipo de captura", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 206, 015, 0, string.Empty, ' ', "Valor líquido do CV/NSU", "valor_liquido_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 221, 015, 0, string.Empty, ' ', "Valor líquido da primeira parcela", "valor_liquido_primeira_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 236, 015, 0, string.Empty, ' ', "Valor líquido das demais parcelas", "valor_liquido_demais_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 251, 008, 0, string.Empty, ' ', "Número do terminal", "numero_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 259, 003, 0, string.Empty, ' ', "Sigla do país", "sigla_pais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 262, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));

            #endregion
        }
    }
}
