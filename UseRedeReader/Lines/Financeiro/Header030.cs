using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("030", "Header do Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Header030Rede : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public Header030Rede()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 008, 0, string.Empty, ' ', "Data de emissão (DDMMAAAA)", "data_emissao_ddmmaaaa"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 008, 0, string.Empty, ' ', "Rede", "rede"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 034, 0, string.Empty, ' ', "Extrato de Movimentação Financeira", "extrato_movimentacao_financeira"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 054, 022, 0, string.Empty, ' ', "Nome	comercial (grupo/matriz)", "nome_comercial_grupo_matriz"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 076, 006, 0, string.Empty, ' ', "Sequência do movimento", "sequencia_movimento"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 082, 009, 0, string.Empty, ' ', "Nº PV Grupo ou Matriz", "numero_pv_grupo_matriz"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 091, 015, 0, string.Empty, ' ', "Tipo de processamento", "tipo_processamento"));
             this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 106, 020, 0, string.Empty, ' ', "Versão do arquivo", "versao_arquivo"));
            #endregion
        }
    }
}
