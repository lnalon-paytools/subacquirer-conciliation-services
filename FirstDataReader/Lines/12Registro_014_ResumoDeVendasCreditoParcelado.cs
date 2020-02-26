using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("014", "Registro 014 Resumo de Vendas Crédito Parcelado", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line013Model))]
    public class Line014 : RecordEdi
    {
        public Line013Model Model { get; set; }

        public Line014()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 015, string.Empty, ' ', "Número do Resumo de Vendas Crédito Parcelado", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas Crédito Parcelado", "qtde_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor Bruto das Vendas", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 008, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 009, 015, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 010, 003, string.Empty, ' ', "Qtde de parcelas do resumo", "numero_parcelas_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 011, 015, string.Empty, ' ', "Valor líquido da primeira parcela do resumo de vendas", "valor_primeira_parcela_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 012, 008, string.Empty, ' ', "Data de pagamento-liquidação da primeira parcela do resumo de vendas", "data_credito_primeira_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 003, string.Empty, ' ', "Banco de pagto", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 006, string.Empty, ' ', "Agência de pagto", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 015, string.Empty, ' ', "Conta Corrente", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 016, 006, string.Empty, ' ', "Número do Registro no Arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
