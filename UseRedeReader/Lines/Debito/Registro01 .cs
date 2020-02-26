using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("01", "Resumo de vendas", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Registro01 : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public Registro01()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 009, 0, string.Empty, ' ', "Nº de filiação do ponto de venda", "n_de_filiacao_ponto_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, 0, string.Empty, ' ', "Data de crédito", "data_credito");
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 008, 0, string.Empty, ' ', "Data do resumo de vendas", "data_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 009, 0, string.Empty, ' ', "Nº do resumo de vendas", "n_resumo_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 006, 0, string.Empty, ' ', "Quantidade de comprovante de vendas", "quantidade_comprovante_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 015, 0, string.Empty, ' ', "Valor desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 001, 0, string.Empty, ' ', "Tipo de resumo", "tipo_resumo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 006, 0, string.Empty, ' ', "Agência", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 011, 0, string.Empty, ' ', "Conta corrente", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));



            #endregion
        }
    }
}
