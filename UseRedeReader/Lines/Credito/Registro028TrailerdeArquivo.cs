using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("028", "Registro Trailer de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(TrailerModel))]
    public class Trailer028Credito : RecordEdi
    {
        public TrailerModel Model { get; set; }

        public Trailer028Credito()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Quantidade de matrizes", "quantidade_matrizes"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 006, 0, string.Empty, ' ', "Quantidade de registros", "quantidade_registros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 009, 0, string.Empty, ' ', "Número PV grupos", "numero_pv_grupos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 023, 015, 0, string.Empty, ' ', "Valor total bruto", "valor_total_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 038, 006, 0, string.Empty, ' ', "Quantidade de CV/NSUs rejeitados", "quantidade_cv_nsus_rejeitados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 044, 015, 0, string.Empty, ' ', "Valor total rejeitado", "valor_total_rejeitado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 059, 015, 0, string.Empty, ' ', "Valor total rotativo", "valor_total_rotativo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 074, 015, 0, string.Empty, ' ', "Valor total parcelado sem juros", "valor_total_parcelado_sem_juros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 089, 015, 0, string.Empty, ' ', "Valor total parcelado IATA", "valor_total_parcelado_iata"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 104, 015, 0, string.Empty, ' ', "Valor total dólar", "valor_total_dolar"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 119, 015, 0, string.Empty, ' ', "Valor total desconto", "valor_total_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 134, 015, 0, string.Empty, ' ', "Valor total líquido", "valor_total_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 149, 015, 0, string.Empty, ' ', "Valor total gorjeta", "valor_total_gorjeta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 164, 015, 0, string.Empty, ' ', "Valor total da taxa de embarque", "valor_total_taxa_embarque"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 179, 006, 0, string.Empty, ' ', "Quantidade CV/NSU acatados", "quantidade_cv_nsu_acatados"));

            #endregion
        }
    }
}
