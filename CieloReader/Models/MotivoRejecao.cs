using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Models
{
    /// <summary>
    /// Tabela VIII - Motivo de Rejeição
    /// </summary>
    public enum MotivoRejecao
    {
        CartãoInválido = 002,
        OutrosErros = 023,
        TransaçãoDeSaqueComCartãoElectronValorZerado = 031,
        BancoEmissorInválido1 = 039,
        DataDaTransaçãoInválida = 044,
        CódigoDeAutorizaçãoInválido = 045,
        NúmeroDeParcelasInválido = 055,
        TransaçãoFiNanciadaParaEstabelecimentoNãoAutorizado = 056,
        CartãoEmBoletimProtetor = 057,
        NúmeroDeCartãoInválido1 = 061,
        TransaçãoNãoAutorizada1 = 066,
        TransaçãoNãoAutorizada2 = 067,
        TransaçãoNãoAutorizada3 = 069,
        TransaçãoNãoAutorizada4 = 070,
        TransaçãoNãoAutorizada5 = 071,
        TransaçãoNãoAutorizada6 = 072,
        TransaçãoInválida = 073,
        ValorDeTransaçãoInválido = 074,
        NúmeroDeCartãoInválido2 = 075,
        TransaçãoNãoAutorizada7 = 077,
        TransaçãoNãoAutorizada8 = 078,
        TransaçãoNãoAutorizada9 = 079,
        TransaçãoNãoAutorizada10 = 080,
        CartãoVencido = 081,
        TransaçãoNãoAutorizada11 = 082,
        TransaçãoNãoAutorizada12 = 083,
        TransaçãoNãoAutorizada13 = 084,
        TransaçãoNãoAutorizada14 = 086,
        BancoEmissorSemComunicação = 092,
        DesbalanceamentoNoPlanoParcelado = 093,
        VendaParceladaParaCartãoEmitidoNoExterior = 094,
        ValorDeParcelaMenorDoQueOPermitido = 097,
        BancoEmissorInválido2 = 099,
        TransaçãoNãoAutorizada15 = 100,
        TransaçãoDuplicada1 = 101,
        TransaçãoDuplicada2 = 102,
        BinNãoCadastrado = 124,
        TransaçãoDeSaqueComCartãoElectronInválida1 = 126,
        TransaçãoDeSaqueComCartãoElectronInválida2 = 128,
        TransaçãoDeSaqueComCartãoElectronInválida3 = 129,
        TransaçãoDeSaqueComCartãoElectronInválida4 = 130,
        TransaçãoDeSaqueComCartãoElectronInválida5 = 133,
        TransaçãoDeSaqueComCartãoElectronInválida6 = 134,
        EstabelecimentoInválidoParaDistribuição = 145,
    }
}
