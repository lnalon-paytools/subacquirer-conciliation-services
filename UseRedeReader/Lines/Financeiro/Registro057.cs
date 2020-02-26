using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("057", " Desagendamento de Parcelas (e-commerce)", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(DesagendamentoParcelasEcommerceModel))]
    public class DesagendamentoParcelasEcommerce : RecordEdi
    {
        public DesagendamentoParcelasEcommerceModel Model { get; set; }

        public DesagendamentoParcelasEcommerce()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV original", "quantidade_matrizes_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV original", "quantidade_registros_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 098, 015, 0, string.Empty, ' ', "Valor do RV original", "numero_pv_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 128, 016, 0, string.Empty, ' ', "Número do cartão", "quantidade_total_resumos_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 144, 008, 0, string.Empty, ' ', "Data da transação ", "valor_total_creditos_normais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 152, 012, 0, string.Empty, ' ', "NSU", "quantidade_creditos_antecipados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 165, 020, 0, string.Empty, ' ', "TID", "valor_total_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 167, 030, 0, string.Empty, ' ', "Número do pedido", "quantidade_ajustes_credito"));

            #endregion
        }
    }
}
