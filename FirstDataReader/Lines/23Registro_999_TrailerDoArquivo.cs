using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("999", "Registro 999 Trailer do Arquivo", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line999Model))]
    public class Line999 : RecordEdi
    {
        public Line999Model Model { get; set; }

        public Line999()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 002, 008, string.Empty, ' ', "Data de Geração do Arquivo", "data_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 003, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 006, string.Empty, ' ', "Qtde de Matriz ", "qtde_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 006, string.Empty, ' ', "Qtde Comprovante de Venda Débito", "qtde_vendas_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 006, 015, string.Empty, ' ', "Valor Bruto de Vendas Débito", "valor_bruto_venda_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Total de Taxa das Vendas Débito", "total_taxa_venda_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 008, 015, string.Empty, ' ', "Valor Líquido de Vendas Débito", "total_liquido_venda_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 009, 015, string.Empty, ' ', "Qtde Comprovante de Venda Crédito", "qtde_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 010, 015, string.Empty, ' ', "Valor Bruto de Vendas Crédito", "valor_bruto_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 011, 015, string.Empty, ' ', "Total de Taxa das Vendas Crédito", "valor_taxa_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 012, 015, string.Empty, ' ', "Valor Líquido de Vendas Crédito ", "valor_liquido_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 013, 006, string.Empty, ' ', "Qtde Comprovante de Venda Crédito Parcelado", "qtde_vendas_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 014, 015, string.Empty, ' ', "Valor Bruto de Vendas Crédito Parcelado", "valor_bruto_vendas_creditos_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 015, 006, string.Empty, ' ', "Total de Taxa das Vendas Crédito Parcelado", "valor_taxa_vendas_creditos_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Valor Líquido de Vendas Crédito Parcelado", "valor_liquido_vendas_creditos_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 017, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
