using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("055", " Débitos Pendentes - (e-commerce)", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(DebitosPendentesEcommerceModel))]
    public class DebitosPendentesModel055 : RecordEdi
    {
        public DebitosPendentesEcommerceModel Model { get; set; }

        public DebitosPendentesModel055()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 016, 0, string.Empty, ' ', " Número do Cartão ", "quantidade_matrizes_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 012, 0, string.Empty, ' ', "Data da Transação “CV” ", "quantidade_registros_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 032, 008, 0, string.Empty, ' ', "Número do RV original ", "numero_pv_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 040, 006, 0, string.Empty, ' ', "Nº PV Original ", "quantidade_total_resumos_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 046, 015, 0, string.Empty, ' ', "Valor da transação ", "valor_total_creditos_normais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 061, 009, 0, string.Empty, ' ', "Número do NSU (motivos 16, 18 e 23) ", "quantidade_creditos_antecipados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 070, 009, 0, string.Empty, ' ', "Número da autorização", "valor_total_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 079, 020, 0, string.Empty, ' ', "TID ", "quantidade_ajustes_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 099, 030, 0, string.Empty, ' ', "Número Pedido", "valor_total_ajustes_credito"));

            #endregion
        }
    }
}
