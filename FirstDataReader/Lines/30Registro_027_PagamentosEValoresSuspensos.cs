using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("027", "Registro 027 Pagamentos e Valores Suspensos", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line027Model))]
    public class Line027 : RecordEdi
    {
        public Line027Model Model { get; set; }

        public Line027()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 003, 015, string.Empty, ' ', "Número do Resumo de Venda", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 006, string.Empty, ' ', "Qtde de Comprovante de Vendas do Lote", "qtde_comprovantes"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 001, string.Empty, ' ', "Tipo de Venda do Resumo (Débito, Crédito, Parcelado)", "tipo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 006, 008, string.Empty, ' ', "Data do Resumo de Venda", "data_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor de Pagamento", "valor_pagamento_suspenso"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 008, 008, string.Empty, ' ', "Data Original de Pagamento do Resumo de Vendas", "data_pagamento_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 009, 008, string.Empty, ' ', "Data de Suspensão do Pagamento", "data_suspensao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 002, string.Empty, ' ', "Número da Parcela do Resumo de Venda", "parcela_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 011, 002, string.Empty, ' ', "Total de Parcelas do Resumo de Venda", "total_parcelas_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 012, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
