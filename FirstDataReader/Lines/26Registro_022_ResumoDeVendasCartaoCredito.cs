using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("022", "Registro 022 - Resumo de Vendas Cartão Crédito", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line022Model))]
    public class Line022 : RecordEdi
    {
        public Line022Model Model { get; set; }

        public Line022()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 015, string.Empty, ' ', "Código do Cliente que receberá para pagto", "codigo_cliente_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 015, string.Empty, ' ', "Nº da Instrução de Pagamento", "oc_doc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 006, string.Empty, ' ', "Valor de Pagamento", "valor_pagto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Tipo de Operação - Fixo C", "tipo_operacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, string.Empty, ' ', "Tipo do Crédito", "tipo_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 015, string.Empty, ' ', "Situação do Pagamento", "status_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, string.Empty, ' ', "Banco de Pagamento", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 008, string.Empty, ' ', "Agência de Pagamento", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 003, string.Empty, ' ', "Conta Corrente de Pagamento", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 012, 006, string.Empty, ' ', "Nº do resumo de vendas crédito", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 013, 015, string.Empty, ' ', "Data do Resumo de Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 014, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas Crédito", "qtde_comprovantes_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 006, string.Empty, ' ', "Código da Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 006, string.Empty, ' ', "Valor Bruto do Resumo de Vendas do Cartão", "valor_bruto_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 017, 006, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 018, 006, string.Empty, ' ', "Valor Líquido do Resumo de Vendas (Valor Líquido Original)", "valor_liquido_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 019, 006, string.Empty, ' ', "Data de Vencimento Original do Resumo de Vendas", "data_vencimento_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 020, 006, string.Empty, ' ', "Código do Cliente que capturou a Venda", "codigo_cliente_origem_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 021, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));
            
            #endregion
        }
    }
}
