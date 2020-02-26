using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;

namespace GlobalReader.Lines
{
    [LineType("L0", "Registro L0 Header de Lote de Transações", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe)]
    public class HeaderLoteEdiGlobal : RecordEdi
    {
        public dynamic Model { get; set; }

        public HeaderLoteEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, 0, string.Empty, ' ', "Data do Movimento", "data_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 002, 0, string.Empty, ' ', "Identificação da Moeda", "identificacao_moeda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 006, 0, string.Empty, ' ', "NSEQ", "nseq"));
            
            #endregion
        }
    }
}
