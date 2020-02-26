using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("020", "Registro 020 - Resumo de Vendas Cartão de Débito", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line020Model))]
    public class Line020 : RecordEdi
    {
        public Line020Model Model { get; set; }

        public Line020()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 008, string.Empty, ' ', "Código do Cliente que receberá o pagto", "codigo_cliente_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data de Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 020, string.Empty, ' ', "Número da instrução de pagto", "oc_doc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, string.Empty, ' ', "Valor de Pagamento", "valor_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 001, string.Empty, ' ', "Tipo de operação - fixo c", "tipo_operacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 007, 001, string.Empty, ' ', "Tipo do Crédito", "tipo_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 008, 001, string.Empty, ' ', "Situação do Pagamento", "status_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 003, string.Empty, ' ', "Banco de Pagamento", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 006, string.Empty, ' ', "Agência de Pagamento", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 015, string.Empty, ' ', "Conta Corrente de Pagto", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 012, 015, string.Empty, ' ', "Número do Resumo de Vendas Débito", "numero_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 013, 008, string.Empty, ' ', "Data do Resumo de Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 014, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas Débito", "qtde_comprovantes_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 003, string.Empty, ' ', "Código Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Valor Bruto do Resumo de Vendas Débito", "valor_bruto_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 017, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 018, 015, string.Empty, ' ', "Código do Cliente que capturou a venda", "codigo_cliente_origem_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 019, 006, string.Empty, ' ', "Número do Registro no arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
