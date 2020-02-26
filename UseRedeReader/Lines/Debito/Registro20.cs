using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("20", " Detalhamento dos comprovantes de vendas (exclusivo para operadoras de celular)", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Registro20 : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public Registro20()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 009, 0, string.Empty, ' ', "Número de filiação da matriz ou grupo comercial", "n_filiacao_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 009, 0, string.Empty, ' ', "Nº Resumo de vendas", "numero_resumo_venda");
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 008, 0, string.Empty, ' ', "Data de CV", "data_cv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 015, 0, string.Empty, ' ', "Valor da Recarga", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 012, 0, string.Empty, ' ', "Número do Comprovantes ", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, 0, string.Empty, ' ', "Número	do	telefone	(DDDXXXXX9999)", "total_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 001, 0, string.Empty, ' ', "Bandeira", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 007, 0, string.Empty, ' ', "Código de autorização", "tipo_transacao"));

            #endregion
        }
    }
}
