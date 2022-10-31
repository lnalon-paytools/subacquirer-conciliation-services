using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Debito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("05,", " Detalhamento dos comprovantes de vendas", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(ComprovanteVendaModel))]
    public class Registro05 : RecordEdi
    {
        public ComprovanteVendaModel Model { get; set; }

        public Registro05()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 009, 0, string.Empty, ' ', "N.º de filiação do ponto de venda", "n_filiacao_ponto_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 009, 0, string.Empty, ' ', "Nº Resumo de vendas", "numero_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 004, 008, 0, string.Empty, ' ', "Data do CV", "data_cv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 006, 015, 0, string.Empty, ' ', "Valor desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, 0, string.Empty, ' ', "Total líquido", "total_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 019, 0, string.Empty, ' ', "Numero do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 001, 0, string.Empty, ' ', "Tipo de transação", "tipo_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 012, 0, string.Empty, ' ', "Numero do CV", "numero_cv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 011, 008, 0, string.Empty, ' ', "Data do credito", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 002, 0, string.Empty, ' ', "Status da transação", "status_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 013, 006, 0, string.Empty, ' ', "Hora da transação", "hora_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 008, 0, string.Empty, ' ', "Numero terminal", "numero_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 002, 0, string.Empty, ' ', "Tipo de captura", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 005, 0, string.Empty, ' ', "reservado", "reservado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 017, 015, 0, string.Empty, ' ', "Valor da compra", "valor_compra"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 018, 015, 0, string.Empty, ' ', "Valor do saque", "valor_saque"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 006, 0, string.Empty, ' ', "Codigo autorizaçao", "cod_autorizacao"));

            #endregion
        }
    }
}
