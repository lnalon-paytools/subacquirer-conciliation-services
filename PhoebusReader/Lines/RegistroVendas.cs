using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using PhoebusReader.Models;

namespace PhoebusReader.Lines
{
    [LineType("002", "Registro Vendas", DelimitationType.Semicolon, TypeRecordEdi.TreDetalhe,typeof(RegistroVendasModel))]
    public class RegistroVendas : RecordEdi
    {
        public RegistroVendasModel Model { get; set; }

        public RegistroVendas()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, string.Empty, ' ', "Tipo registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 010, string.Empty, ' ', "Nº Seq. do registro", "nsq_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 008, string.Empty, ' ', "Nº logico do terminal", "n_logico_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 010, string.Empty, ' ', "Data e hora de inicio da transação", "data_inicio_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 010, string.Empty, ' ', "Data e hora de conclusão da transação", "data_conclusao_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 010, string.Empty, ' ', "Data e hora de conhecimento da transação", "data_conhecimento_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 006, string.Empty, ' ', "Identificado do lojista", "identificacao_lojista"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 003, string.Empty, ' ', "Ramo de atividade", "ramo_atividade"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 001, string.Empty, ' ', "Tipo de Pessoa", "tipo_pessoa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 015, string.Empty, ' ', "CNPJ/CNPJ", "cpnf_cpnj"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 020, string.Empty, ' ', "Número identificado da transação na play store", "numero_transacao_play_store"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 003, string.Empty, ' ', "Tipo de transação", "tipo_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.EdiAlphaAliEsquerda_____, 013, 050, string.Empty, ' ', "Descrição do tipo Transação", "descricao_tipo_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 002, string.Empty, ' ', "Situação da transação", "situacao_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 100, string.Empty, ' ', "Versao do Client", "versao_client"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 100, string.Empty, ' ', "Versão do server", "versao_server"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 010, string.Empty, ' ', "Procedimento para resolução manual", "procedimento_resolucao_manual"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 018, 012, string.Empty, ' ', "Valor da transação", "valor_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 003, string.Empty, ' ', "Código de retorno do autorizador", "cod_retorno_autorizador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 100, string.Empty, ' ', "Mensagem de erro retornada pelo autorizador", "msg_erro_autorizador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 021, 050, string.Empty, ' ', "Código de autorização", "cod_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 010, string.Empty, ' ', "Identificação da transaçãoa", "identificacao_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 023, 001, string.Empty, ' ', "Tempo de resposta do autorizador", "tempo_resposta_autorizador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 024, 003, string.Empty, ' ', "Houve erro de comunicação entre Conc. e Autor.", "houve_erro_comunicacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 025, 100, string.Empty, ' ', "Código de retorno do autorizador no desfazimento.", "cod_retorno_autorizador_desfazimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 026, 050, string.Empty, ' ', "Mensagem de erro retornada pelo autorizador no desfazimento.", "msg_erro_autorizador_desfazimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 027, 050, string.Empty, ' ', "Codigo de retorno do autorizacao retornado pelo autorizador no desfazimento", "cod_retorno_autorizacao_desfazimento"));      
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 028, 010, string.Empty, ' ', "Tempo de resposta do autorizador.", "tempo_resposta_autirizador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 029, 020, string.Empty, ' ', "Número identificador da transacao original", "numero_identificador_transacao_ori"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 002, string.Empty, ' ', "Data e hora de inicio da Transação Original", "data_inicio_transacao_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 031, 020, string.Empty, ' ', "Tipo do terminal", "tipo_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 032, 020, string.Empty, ' ', "Fabricante", "fabricante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 033, 020, string.Empty, ' ', "Modelo terminal", "modelo_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 034, 050, string.Empty, ' ', "Numero de serie do Terminal Fisico", "numero_serie_terminal_fisico"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 035, 050, string.Empty, ' ', "Numero de serie do SimCard", "numero_serie"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 036, 020, string.Empty, ' ', "Nome da adquirente", "nome_adquirente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 037, 020, string.Empty, ' ', "Nome da bandeira", "nome_bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 038, 032, string.Empty, ' ', "Identificador do lojista da Adquirente", "identificador_lojista_adquirente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 039, 009, string.Empty, ' ', "Stone Code", "stone_code"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 040, 008, string.Empty, ' ', "Identificador do terminal para rede adquirente", "identificador_terminal_adquirente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 041, 002, string.Empty, ' ', "Forma de entrada do cartao", "forma_entrada_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 042, 002, string.Empty, ' ', "Captura de senha", "captura_senha"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 043, 002, string.Empty, ' ', "Fallback", "fallback"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 044, 019, string.Empty, ' ', "Numero do cartao mascarado", "n_cartao_mascarado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 045, 030, string.Empty, ' ', "AID do cartão", "aid_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 046, 002, string.Empty, ' ', "Quatidade de parcelas", "qtd_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 047, 002, string.Empty, ' ', "Origem da transação", "origem_transcao"));
            

            #endregion
        }
    }
}
