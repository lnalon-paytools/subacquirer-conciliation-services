using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("012", "Registro 012 Resumo de Vendas Cartão de Crédito", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line012Model))]
    public class Line012 : RecordEdi
    {
        public Line012Model Model { get; set; }

        public Line012()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 015, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 015, string.Empty, ' ', "Número do Resumo de Venda Cartão de Crédito", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 006, string.Empty, ' ', "Qtde de Comprovantes de Vendas Crédito", "qtde_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor Bruto das Vendas", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 008, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 009, 015, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 010, 008, string.Empty, ' ', "Data de pagto-liquidação", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 003, string.Empty, ' ', "Banco de pagto", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 006, string.Empty, ' ', "Agência de pagto", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 015, string.Empty, ' ', "Conta Corrente para Pagto", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 014, 006, string.Empty, ' ', "Número do Registro no Arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
