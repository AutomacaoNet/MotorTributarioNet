//                      Projeto: Motor Tributario
//          Biblioteca C# para Cálculos Tributários Do Brasil
//                    NF-e, NFC-e, CT-e, SAT-Fiscal
//
//  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la
// sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela
// Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério)
// qualquer versão posterior.
//
//  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM
// NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU
// ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor
// do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)
//
//  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto
// com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,
// no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.
// Você também pode obter uma copia da licença em:
// https://github.com/AutomacaoNet/MotorTributarioNet/blob/master/LICENSE

namespace MotorTributarioNet.Impostos
{
    /// <summary>
    /// Interface para resultado do cálculo do IBS Municipal (Imposto sobre Bens e Serviços - componente municipal)
    /// Reforma Tributária - LC 214/2025
    /// </summary>
    public interface IResultadoCalculoIbsMunicipal
    {
        /// <summary>
        /// Base de cálculo do IBS Municipal
        /// Fórmula: vProd + vServ + vFrete + vSeg + vOutro + vII - vDesc - vPis - vCofins - vIcms - vIcmsUfDest - vFcp - vFcpUfDest - vIcmsMono - vIssqn + vIS
        /// </summary>
        decimal BaseCalculo { get; }

        /// <summary>
        /// Valor do IBS Municipal calculado
        /// </summary>
        decimal Valor { get; }

        /// <summary>
        /// Base de cálculo do IBS Municipal com precisão cheia, antes do arredondamento para 2 casas
        /// </summary>
        decimal BaseCalculoSemArredondamento { get; }

        /// <summary>
        /// Valor do IBS Municipal com precisão cheia, antes do arredondamento para 2 casas.
        /// Permite à aplicação escolher o próprio critério de arredondamento.
        /// </summary>
        decimal ValorSemArredondamento { get; }
    }
}
