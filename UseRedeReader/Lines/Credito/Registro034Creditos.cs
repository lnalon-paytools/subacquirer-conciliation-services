using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("034", "Registro Creditos 1", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(CreditosModel))]
    public class RegistroCreditos034 : RecordEdi
    {
        public CreditosModel Model { get; set; }

        public RegistroCreditos034()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV centralizador", "numero_pv_centralizador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do documento", "numero_documento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 008, 0, string.Empty, ' ', "Data do lançamento (DDMMAAAA)", "data_lancamento_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 015, 0, string.Empty, ' ', "Valor do CV / NSU ", "valor_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 045, 016, 0, string.Empty, ' ', "Número do cartão ", "c_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 061, 012, 0, string.Empty, ' ', "Número do CV / NSU ", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 073, 006, 0, string.Empty, ' ', "Nº Autorização ", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 079, 020, 0, string.Empty, ' ', "TID ", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 099, 030, 0, string.Empty, ' ', "Número do Pedido", "data_movimento_ddmmaaaa"));
            #endregion
        }
    }
}
