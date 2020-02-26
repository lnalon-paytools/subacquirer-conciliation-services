using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("005", "Registro Request", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(RequestModel))]
    public class RegistroRequest005 : RecordEdi
    {
        public RequestModel Model { get; set; }

        public RegistroRequest005()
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
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 038, 015, 0, string.Empty, ' ', "Valor da transação CV/NSU", "valor_transacao_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 053, 008, 0, string.Empty, ' ', "Data da transação CV/NSU (DDMMAAAA)", "data_transacao_cv_nsu_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 061, 015, 0, string.Empty, ' ', "Referência", "referencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 076, 015, 0, string.Empty, ' ', "Número do Processo", "numero_processo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 091, 012, 0, string.Empty, ' ', "Número do CV/NSU", "numero_cv_nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 103, 006, 0, string.Empty, ' ', "Código da Autorização", "codigo_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 109, 004, 0, string.Empty, ' ', "Código do Request", "codigo_request"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 113, 008, 0, string.Empty, ' ', "Limite de envio dos documentos (ddmmaaaa)", "limite_envio_documentos_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 121, 001, 0, string.Empty, ' ', "Bandeira (2)", "bandeira_2"));
            //this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 122, 902, 0, string.Empty, ' ', "Livre", "livre"));


            #endregion
        }
    }
}
