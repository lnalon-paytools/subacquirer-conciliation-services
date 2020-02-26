using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace FirstDataReader.Lines
{
    [LineType("005", "Registro 201 - Trailer Matriz", DelimitationType.Comma, TypeRecordEdi.TreHeader)]
    public class Line005 : RecordEdi
    {
        public Line005()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 008, string.Empty, ' ', "Data de Geração do Arquivo", "data_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 006, string.Empty, ' ', "Qtd de Comprovante de Venda Débito", "quantidade_comprovante_venda_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 015, string.Empty, ' ', "Valor Total de Vendas Débito", "valor_bruto_vendas_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 015, string.Empty, ' ', "Total de Taxa Descontada sobre Vendas Débito", "total_taxas_vendas_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, string.Empty, ' ', "Valor Líquido Total de Venda Débito", "valor_liquido_vendas_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 006, string.Empty, ' ', "Qtde de Comprovante de Venda Crédito", "quantidade_comprovante_venda_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, string.Empty, ' ', "Valor Total de Vendas Crédito", "valor_bruto_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 015, string.Empty, ' ', "Total de Taxa Descontada sobre Vendas Crédito", "total_taxas_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 015, string.Empty, ' ', "Valor Líquido Total de Vendas Crédito", "valor_liquido_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 006, string.Empty, ' ', "Qtde de Comprovante de Venda Crédito Parcelado", "quantidade_comprovante_venda_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 015, string.Empty, ' ', "Valor Total de Vendas Crédito Parcelado", "valor_bruto_vendas_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 015, string.Empty, ' ', "Total de Taxa Descontada sobre Vendas Crédito Parcelado", "total_taxa_vendas_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 015, string.Empty, ' ', "Valor Líquido Total de Vendas Crédito Parcelado", "valor_liquido_vendas_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 006, string.Empty, ' ', "Seqüência do Registro no Arquivo", "numero_sequencia_registro"));
            
            #endregion
        }
    }
}
