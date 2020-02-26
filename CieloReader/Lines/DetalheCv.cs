using BaseReader.Edi;
using BaseReader.EDI;
using System;
using System.Globalization;
using BaseReader.Edi.Enuns;
using CieloReader.Models;


namespace CieloReader.Lines
{
    [LineType("2", "Detalhe CV", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe, typeof(ComprovanteVendaModel))]
    public class DetalheCvEdiCielo : RecordEdi
    {
        public ComprovanteVendaModel Model { get; set; }

        public DetalheCvEdiCielo()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento Submissor", "estabalecimento_submissor"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 007, 0, string.Empty, ' ', "Número do RO", "numero_ro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 019, 0, string.Empty, ' ', "Número do cartão truncado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 038, 008, 0, string.Empty, ' ', "Data da venda/ajuste", "data_venda_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 046, 001, 0, string.Empty, ' ', "Sinal do valor da compra ou valor da parcela", "sinal_valor_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 047, 013, 0, string.Empty, ' ', "Valor da compra ou valor da parcela", "valor_compra"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 060, 002, 0, string.Empty, ' ', "Parcela", "parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 062, 002, 0, string.Empty, ' ', "Total de parcelas", "total_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 064, 003, 0, string.Empty, ' ', "Motivo da rejeição", "motivo_rejeicao"));//Tabela VIII (anexo)
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 067, 006, 0, string.Empty, ' ', "Código de autorização", "codigo_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 073, 020, 0, string.Empty, ' ', "TID", "tid"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 093, 006, 0, string.Empty, ' ', "NSU/DOC", "nsu"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 099, 013, 0, string.Empty, ' ', "Valor Complementar", "valor_complementar"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 112, 002, 0, string.Empty, ' ', "Dig - Cartão", "dig_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 114, 013, 0, string.Empty, ' ', "Valor total da venda no caso de Parcelado Loja", "valor_total_venda_parcelado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 127, 013, 0, string.Empty, ' ', "Valor da próxima parcela", "valor_proxima_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 140, 009, 0, string.Empty, ' ', "Número da Nota Fiscal ", "numero_notal_fiscal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 149, 004, 0, string.Empty, ' ', "Indicador de cartão emitido no exterior", "indicador_cartao_exterior"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 153, 008, 0, string.Empty, ' ', "Número lógico do terminal", "numero_logico_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 161, 002, 0, string.Empty, ' ', "Identificador de taxa de embarque ou valor de entrada", "identificador_taxa_embarque"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 163, 020, 0, string.Empty, ' ', "Referência/código do pedido", "referencia_pedido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 183, 006, 0, string.Empty, ' ', "Hora da transação", "hora_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 189, 029, 0, string.Empty, ' ', "Número único da transação", "numero_unico_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 218, 001, 0, string.Empty, ' ', "Indicador Cielo Premia", "indicador_cielo_premia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 219, 032, 0, string.Empty, ' ', "Uso Cielo", "uso_cielo"));
            #endregion
        }
    }
}

