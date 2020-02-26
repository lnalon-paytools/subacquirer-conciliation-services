using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using CieloReader.Models;

namespace CieloReader.Lines
{
    [LineType("0", "Header", DelimitationType.TextEdi, TypeRecordEdi.TreHeader,typeof(HeaderModel))]
    public class HeaderEdiCielo : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public HeaderEdiCielo()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento Matriz", "estabelecimento_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 012, 008, 0, string.Empty, ' ', "Data de processamento", "data_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 020, 008, 0, string.Empty, ' ', "Período inicial", "periodo_inicial"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 028, 008, 0, string.Empty, ' ', "Período final", "periodo_final"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 036, 007, 0, string.Empty, ' ', "Sequência", "sequencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 043, 005, 0, string.Empty, ' ', "Empresa adquirente", "empresa_adquirente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 048, 002, 0, string.Empty, ' ', "Opção de extrato", "opcao_extrato"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 050, 001, 0, string.Empty, ' ', "VAN", "van"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 051, 020, 0, string.Empty, ' ', "Caixa Postal", "caixa_postal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 071, 003, 0, string.Empty, ' ', "Versão Layout", "versao_layout"));
            #endregion
        }
    }
}
