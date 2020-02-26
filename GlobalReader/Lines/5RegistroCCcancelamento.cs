using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using GlobalReader.Models;

namespace GlobalReader.Lines
{
    [LineType("CC", "Registro CC – Cancelamento", DelimitationType.TextEdi, TypeRecordEdi.TreHeader,typeof(CancellationModel))]
    public class RegistroCancelamentoEdiGlobal : RecordEdi
    {
        public CancellationModel Model { get; set; }

        public RegistroCancelamentoEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 015, 0, string.Empty, ' ', "Identificação da Loja", "identificacao_loja"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 012, 0, string.Empty, ' ', "NSU Host da transação original", "nsu_host_transacao_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 030, 008, 0, string.Empty, ' ', "Data da transação original", "data_transacao_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 038, 002, 0, string.Empty, ' ', "Número da parcela", "numero_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 040, 012, 0, string.Empty, ' ', "NSU Host da transação", "nsu_host_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 052, 008, 0, string.Empty, ' ', "Data da transação", "data_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 060, 006, 0, string.Empty, ' ', "Horário da transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 066, 001, 0, string.Empty, ' ', "Meio de Captura", "meio_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 067, 030, 0, string.Empty, ' ', "Código do Pedido", "codigo_pedido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 097, 006, 0, string.Empty, ' ', "NSEQ", "nseq"));

            #endregion
        }
    }
}
