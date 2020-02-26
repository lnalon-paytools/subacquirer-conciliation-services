using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("008", " CV/NSU rotativo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(CvNsuRotativoModel))]
    public class CVNsuRotativo008 : RecordEdi
    {
        public CvNsuRotativoModel Model { get; set; }

        public CVNsuRotativo008()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV", "numero_RV"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 022, 008, 0, string.Empty, ' ', "Data do CV/NSU (DDMMAAAA)", "data_cv_nsu_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Zeros", "zeros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 038, 015, 0, string.Empty, ' ', "Valor do CV/NSU", "valor_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 053, 015, 0, string.Empty, ' ', "Valor da gorjeta", "valor_gorjeta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 068, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 084, 003, 0, string.Empty, ' ', "Status do CV/NSU (4)", "status_cv_nsu_4"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 087, 012, 0, string.Empty, ' ', "Número do CV/NSU", "numero_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 099, 013, 0, string.Empty, ' ', "Número de referência", "numero_referencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 112, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 127, 006, 0, string.Empty, ' ', "Nº autorização", "numero_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 133, 006, 0, string.Empty, ' ', "Hora da transação (HHMMSS)", "hora_transacao_hhmmss"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 139, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 155, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 171, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 187, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 203, 001, 0, string.Empty, ' ', "Tipo de captura", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 204, 015, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 219, 008, 0, string.Empty, ' ', "Número do terminal", "numero_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 227, 003, 0, string.Empty, ' ', "Sigla do país", "sigla_pais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 230, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));

            #endregion
        }
    }
}
