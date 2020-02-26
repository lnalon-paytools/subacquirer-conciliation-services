using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("024", "Registro 024 Resumo de Vendas Crédito Parcelado", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line024Model))]
    public class Line024 : RecordEdi
    {
        public Line024Model Model { get; set; }

        public Line024()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente que Receberá o Pagto", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data de Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 020, string.Empty, ' ', "Nº da Instrução de Pagto", "oc_doc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, string.Empty, ' ', "Valor de Pagamento", "valor_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 001, string.Empty, ' ', "Tipo de Operação - Fixo C", "tipo_operacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 001, string.Empty, ' ', "Tipo do Crédito", "tipo_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 001, string.Empty, ' ', "Situação do Pagamento", "status_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 002, string.Empty, ' ', "Nº da Parcela do Resumo de Vendas Parcelado", "parcela_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 010, 002, string.Empty, ' ', "Total de Parcelas do Resumo de Vendas Crédito Parcelado", "total_parcelas_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 003, string.Empty, ' ', "Banco de Pagamento", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 006, string.Empty, ' ', "Agência de Pagamento", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 015, string.Empty, ' ', "Conta Corrente de Pagamento", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 014, 015, string.Empty, ' ', "Nº do Resumo de Vendas Crédito Parcelado", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 015, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 016, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas Crédito Parcelado", "qtde_comprovante_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 003, string.Empty, ' ', "Código da Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 018, 015, string.Empty, ' ', "Valor Bruto do Resumo de Vendas Crédito Parcelado", "valor_bruto_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 019, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 020, 015, string.Empty, ' ', "Valor Líquido da Parcela de Venda do Resumo de Vendas Parcelado (valor original)", "valor_liquido_parcela_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 021, 008, string.Empty, ' ', "Vencimento Original da Parcela do Resumo", "data_vencto_parcela_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 008, string.Empty, ' ', "Código do Cliente que capturou a venda", "codigo_cliente_origem_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 023, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
