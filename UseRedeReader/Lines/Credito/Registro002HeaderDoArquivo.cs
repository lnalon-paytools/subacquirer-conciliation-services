using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("002", "Header do Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Header002Credito : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public Header002Credito()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 004, 008, 0, string.Empty, ' ', "Data de emissão (DDMMAAAA)", "data_emissao_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 008, 0, string.Empty, ' ', "Rede", "rede"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 030, 0, string.Empty, ' ', "Extrato eletrônico de vendas", "extrato_eletronico_vendas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 050, 022, 0, string.Empty, ' ', "Nome	comercial (grupo/matriz)", "nome_comercial_grupo_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 072, 006, 0, string.Empty, ' ', "Sequência do movimento", "sequencia_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 078, 009, 0, string.Empty, ' ', "Nº PV Grupo ou Matriz", "numero_pv_grupo_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 087, 015, 0, string.Empty, ' ', "Tipo de movimento", "tipo_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 102, 020, 0, string.Empty, ' ', "Versão do arquivo", "versao_arquivo"));
            //this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 122, 903, 0, string.Empty, ' ', "Livre", "livre"));


            #endregion
        }
    }
}
