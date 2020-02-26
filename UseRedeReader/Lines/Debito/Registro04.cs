using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("04", " Total do Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Registro04 : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public Registro04()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 009, 0, string.Empty, ' ', "Nº de filiação da matriz", "n_filiacao_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 006, 0, string.Empty, ' ', "Quantidade de resumos de vendas acatados", "quantidade_resumo_vendas");
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 006, 0, string.Empty, ' ', "Quantidade de comprovantes de vendas", "quantidade_comprovante_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 015, 0, string.Empty, ' ', "Total bruto", "total_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 015, 0, string.Empty, ' ', "Total desconto", "total_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 015, 0, string.Empty, ' ', "Total líquido", "total_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 015, 0, string.Empty, ' ', "Valor bruto pré-datado", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, 0, string.Empty, ' ', "Desconto pré-datado", "desconto_pre_datado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 015, 0, string.Empty, ' ', "Líquido pré-datado", "liquido_pre_datado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 006, 0, string.Empty, ' ', "Total de registro no arquivo", "total_registro_arquivo"));




            #endregion
        }
    }
}
