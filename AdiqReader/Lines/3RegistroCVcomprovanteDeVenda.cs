using AdiqReader.Models;
using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace AdiqReader.Lines
{
    [LineType("CV", "Registro CV comprovante de venda", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe,typeof(SalesReceiptModel))]
    public class RegistroCvEdiGlobal : RecordEdi
    {
        public SalesReceiptModel Model { get; set; }

        public RegistroCvEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 015, 0, string.Empty, ' ', "Identificação da Loja", "identificacao_loja"));
            //this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 012, 0, string.Empty, ' ', "NSU Host da transação", "nsu_host_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 461, 012, 0, string.Empty, ' ', "NSU Host da transação", "nsu_host_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 030, 008, 0, string.Empty, ' ', "Data da transação", "data_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 038, 006, 0, string.Empty, ' ', "Horário da transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 044, 001, 0, string.Empty, ' ', "Tipo de lançamento", "tipo_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 045, 008, 0, string.Empty, ' ', "Data de lançamento", "data_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 053, 001, 0, string.Empty, ' ', "Tipo do Produto", "tipo_produto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 054, 001, 0, string.Empty, ' ', "Meio de Captura", "meio_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 055, 011, 0, string.Empty, ' ', "Valor Bruto da Venda", "valor_bruto_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 066, 011, 0, string.Empty, ' ', "Valor do Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 077, 011, 0, string.Empty, ' ', "Valor Líq da Venda", "valor_liquido_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 088, 019, 0, string.Empty, ' ', "Número do Cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 107, 002, 0, string.Empty, ' ', "Número da Parcela", "numero_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 109, 002, 0, string.Empty, ' ', "Número total de parcelas", "numero_total_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 111, 012, 0, string.Empty, ' ', "NSU Host da parcela", "nsu_host_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 123, 011, 0, string.Empty, ' ', "Valor Bruto da Parcela", "valor_bruto_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 134, 011, 0, string.Empty, ' ', "Valor do Desconto da Parcela", "valor_desconto_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 145, 011, 0, string.Empty, ' ', "Valor líquido da parcela", "valor_liquido_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 156, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 159, 006, 0, string.Empty, ' ', "Agência", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 165, 011, 0, string.Empty, ' ', "Conta", "conta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 176, 012, 0, string.Empty, ' ', "Código de Autorização", "codigo_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 188, 003, 0, string.Empty, ' ', "Código da Bandeira", "codigo_bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 191, 003, 0, string.Empty, ' ', "Código do Produto", "codigo_produto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 194, 011, 0, string.Empty, ' ', "Valor Tx Interchange/Tarifa Parcela", "valor_tx_interchange_tarifa_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 205, 011, 0, string.Empty, ' ', "Valor Tx Administração", "valor_tx_administracao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 216, 011, 0, string.Empty, ' ', "Valor Tx Interchange/Tarifa Parcela", "valor_tx_interchange_tarifa_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 227, 011, 0, string.Empty, ' ', "Valor Tx Administração Parcela", "valor_tx_administracao_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 238, 011, 0, string.Empty, ' ', "Valor Redutor DCC (conversor de moedas)", "valor_redutor_dcc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 249, 011, 0, string.Empty, ' ', "Valor Tx de antecipação", "valor_tx_antecipacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 260, 011, 0, string.Empty, ' ', "Valor líquido antecipado", "valor_liquido_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 271, 002, 0, string.Empty, ' ', "Tipo de Transação", "tipo_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 273, 030, 0, string.Empty, ' ', "Código do Pedido", "codigo_pedido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 303, 003, 0, string.Empty, ' ', "Sigla-Pais", "sigla_pais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 306, 008, 0, string.Empty, ' ', "Número de Terminal", "numero_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 314, 018, 0, string.Empty, ' ', "Id Envelope", "id_envelope"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 332, 006, 0, string.Empty, ' ', "Trace", "trace"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 501, 006, 0, string.Empty, ' ', "NSEQ", "nseq"));

            #endregion
        }
    }
}
