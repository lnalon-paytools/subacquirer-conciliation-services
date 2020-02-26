using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("00,", "Cabeçalho do arquivo", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class Registro00 : RecordEdi
    {
        //public HeaderModel Model { get; set; }

        public Registro00()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 009, 0, string.Empty, ' ', "N de filiação de matriz ou grupo comercial", "n_de_filiacao_de_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, 0, string.Empty, ' ', "Data de enmissão (DDMMAAAA)", "data_emissao_ddmmaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 008, 0, string.Empty, ' ', "Data de movimento (DDMMAAAA)", "data_de_movimento_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 039, 0, string.Empty, ' ', "Movimentação diária - Cartões de débito", "movimentacao_diaria_cartoes_de_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 008, 0, string.Empty, ' ', "Rede", "rede"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 026, 0, string.Empty, ' ', "Nome comercial do estabelecimento", "nome_comercial_estabelecimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 006, 0, string.Empty, ' ', "Sequência de Movimento", "sequencia_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 015, 0, string.Empty, ' ', "Tipo de processamento (diário/processamento", "tipo_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 020, 0, string.Empty, ' ', "Versão do arquivo (V1.04-07/10-EEVD)", "versao_arquivo"));


            #endregion
        }
    }
}
