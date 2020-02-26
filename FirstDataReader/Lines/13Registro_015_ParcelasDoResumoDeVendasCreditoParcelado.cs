using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("015", "Registro 015 - Parcelas do Resumo de Vendas Crédito Parcelado", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line015Model))]
    public class Line015 : RecordEdi
    {
        public Line015Model Model { get; set; }

        public Line015()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 015, string.Empty, ' ', "Número do Resumo de Vendas Crédito Parcelado", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas Crédito Parcelado", "qtde_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor líquido do Resumo de Vendas Parcelado", "valor_liquido_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 008, 002, string.Empty, ' ', "Número da parcela do resumo de vendas", "parcela_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 009, 002, string.Empty, ' ', "Número de parcelas do resumo de vendas", "total_parcela_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 010, 015, string.Empty, ' ', "Valor Líquido da Parcela", "valor_liquido_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 011, 008, string.Empty, ' ', "Data de Crédito da Parcela", "data_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 012, 006, string.Empty, ' ', "Número do Registro no Arquivo", "numero_sequencia_registro"));
            
            #endregion
        }
    }
}
