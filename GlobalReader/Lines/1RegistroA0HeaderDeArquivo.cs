using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using GlobalReader.Models;

namespace GlobalReader.Lines
{
    [LineType("A0", "Registro A0 Header de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class HeaderEdiGlobal : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public HeaderEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 006, 0, string.Empty, ' ', "Versão do Layout", "versao_layout"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 009, 008, 0, string.Empty, ' ', "Data de Geração do Arquivo", "data_geracao_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 017, 006, 0, string.Empty, ' ', "Hora de Geração do Arquivo", "hora_geracao_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 023, 006, 0, string.Empty, ' ', "Id. do Movimento", "id_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 029, 030, 0, string.Empty, ' ', "Nome da Administradora", "nome_administradora"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 059, 004, 0, string.Empty, ' ', "Identificação do Remetente", "identificacao_remetente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 063, 009, 0, string.Empty, ' ', "Identificação do Destinário", "identificacao_destinario"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 072, 001, 0, string.Empty, ' ', "Tipo de Processamento", "tipo_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 073, 006, 0, string.Empty, ' ', "NSEQ do registro", "nseq_registro"));

            #endregion
        }
    }
}
