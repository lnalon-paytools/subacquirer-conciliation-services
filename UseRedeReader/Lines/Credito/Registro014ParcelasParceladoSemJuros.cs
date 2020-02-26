using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("014", "Registro Parcelas Parcelado sem Juros", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(ParcelasParceladoSemJurosModel))]
    public class ParcelasParceladoSemJuros014 : RecordEdi
    {
        public ParcelasParceladoSemJurosModel Model { get; set; }

        public ParcelasParceladoSemJuros014()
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
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 022, 008, 0, string.Empty, ' ', "Data do RV (DDMMAAAA)", "data_rv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Brancos", "brancos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 038, 002, 0, string.Empty, ' ', "Número de parcelas", "numero_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 040, 015, 0, string.Empty, ' ', "Valor da parcela bruto", "valor_parcela_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 055, 015, 0, string.Empty, ' ', "Valor do desconto sobre a parcela", "valor_desconto_sobre_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 070, 015, 0, string.Empty, ' ', "Valor da parcela líquida", "valor_parcela_liquida"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 085, 008, 0, string.Empty, ' ', "Data do crédito (DDMMAAAA)", "data_credito"));
            //this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 093, 932, 0, string.Empty, ' ', "Livre", "livre"));
            
            #endregion
        }
    }
}
