using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;

namespace GlobalReader.Lines
{
    [LineType("L9", "Registro L9 Trailer de Lote de Transações", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe)]
    public class TrailerLoteEdiGlobal : RecordEdi
    {
        public dynamic Model { get; set; }

        public TrailerLoteEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 006, 0, string.Empty, ' ', "Total de registros de transação", "total_registros_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 014, 0, string.Empty, ' ', "Total de valores de créditos", "total_valores_creditos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 023, 006, 0, string.Empty, ' ', "NSEQ", "nseq"));

            #endregion
        }
    }
}
