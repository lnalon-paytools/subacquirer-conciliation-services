using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace FirstDataBinReader.Lines
{
    [LineType("999", "Registro 999 Trailer do Arquivo", DelimitationType.Comma, TypeRecordEdi.TreHeader)]
    public class Line999 : RecordEdi
    {
        public Line999()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 008, string.Empty, ' ', "Data de Geração do Arquivo", "data_geracao_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 006, string.Empty, ' ', "Qtde de Matriz no Arquivo (Registro 101)", "qtde_matriz_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 006, string.Empty, ' ', "Total de Comprovante de Venda Débito no Arquivo", "total_comprovante_venda_debito_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 015, string.Empty, ' ', "Valor Bruto de Vendas Débito - Total do Arquivo", "valor_bruto_vendas_debito_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, string.Empty, ' ', "Total do Arquivo de Taxa Descontada sobre Vendas Débito", "total_arquivo_taxa_descontada_sobre_vendas_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 015, string.Empty, ' ', "Valor Líquido de Vendas Débito - Total do Arquivo", "valor_liquido_vendas_debita_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 006, string.Empty, ' ', "Total de Comprovante de Venda Crédito no Arquivo", "total_comprovantes_venda_credito_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 015, string.Empty, ' ', "Valor Bruto de Vendas Crédito - Total do Arquivo", "valor_bruto_vendas_credito_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 015, string.Empty, ' ', "Total do Arquivo de Taxa Descontada sobre Vendas Crédito", "total_arquivo_taxa_descontada_sobre_vendas_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 015, string.Empty, ' ', "Valor Líquido de Vendas Crédito - Total do Arquivo", "valor_liquido_vendas_credito_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 006, string.Empty, ' ', "Total de Comprovante de Venda Crédito Parcelado no Arquivo", "total_comprovante_venda_credito_parcelado_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 015, string.Empty, ' ', "Valor Bruto de Vendas Crédito Parcelado - Total do Arquivo", "valor_bruto_vendas_credito_parcelado_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 015, string.Empty, ' ', "Total do Arquivo de Taxa Descontada sobre Vendas Crédito Parcelado", "total_arquivo_taxa_descontada_sobre_vendas_credito_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 015, string.Empty, ' ', "Valor Líquido de Vendas Crédito Parcelado - Total do Arquivo", "valor_liquido_vendas_credito_parcelado_total_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 006, string.Empty, ' ', "Total de Registros do Arquivo (inclui este registro)", "total_registros_arquivo"));

            #endregion
        }
    }
}
