using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace FirstDataReader.Lines
{
    [LineType("031", "Registro 031 Ajustes Programados (Lançamentos Futuros - Débito ao cliente)", DelimitationType.Comma, TypeRecordEdi.TreHeader)]
    public class Line031 : RecordEdi
    {
        public Line031()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente para o Ajuste", "codigo_cliente_ajustado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data de Liquidação do Ajuste", "data_liquidacao_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 015, string.Empty, ' ', "Número da Instrução do Ajuste", "numero_controle_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, string.Empty, ' ', "Valor Ajustado", "valor_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 001, string.Empty, ' ', "Tipo do Ajuste D - Débito/C - Crédito", "tipo_operacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 003, string.Empty, ' ', "Código do Ajuste (Tabela de Ajuste)", "codigo_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 040, string.Empty, ' ', "Descrição do Ajuste", "descricao_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, string.Empty, ' ', "Código de Referência de Cancelamento ou Processo de Chargeback", "numero_referencia_processo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 010, 008, string.Empty, ' ', "Data de solicitação do Ajuste", "data_solicitacao_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 011, 015, string.Empty, ' ', "Valor Bruto do Ajuste", "valor_solicitacao_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 001, string.Empty, ' ', "Solicitação Total ou Parcial", "tipo_solicitacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 013, 012, string.Empty, ' ', "Numero do Comprovante de Venda", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 020, string.Empty, ' ', "Número de Controle do Cliente (mesma informação enviada na captura)", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 006, string.Empty, ' ', "Número da autorização do emissor do cartão", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 001, string.Empty, ' ', "Tipo de Venda do Resumo (Débito, Crédito, Parcelado). Este campo pode ficar em branco", "tipo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 018, 008, string.Empty, ' ', "Data da Venda do Comprovante", "data_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 019, 015, string.Empty, ' ', "Valor Bruto da Venda", "valor_bruto_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 020, 002, string.Empty, ' ', "Número da Parcela do Comprovante de Venda", "parcela_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 021, 002, string.Empty, ' ', "Total de Parcelas da Venda", "total_parcelas_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 008, string.Empty, ' ', "Código do Cliente que capturou a venda", "codigo_cliente_origem_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 023, 008, string.Empty, ' ', "Nº do Terminal (Ref. a ajustes de aluguel, cobrança de serviços, etc.)", "codigo_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 024, 006, string.Empty, ' ', "Nº de Transações de recarga (utilizado para pagto de comissão", "qtde_transacoes_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 025, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));
                        
            #endregion
        }
    }
}
