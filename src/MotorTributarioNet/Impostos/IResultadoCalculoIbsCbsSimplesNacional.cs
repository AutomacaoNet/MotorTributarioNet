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
    /// Interface para resultado do cálculo do IBS e da CBS do item no Simples Nacional
    /// (grupo gTribSN da NF-e/NFC-e - NT 2026.005), para o optante que não optou pelo
    /// regime regular de IBS/CBS. Todos os valores são devolvidos sem arredondamento.
    /// </summary>
    public interface IResultadoCalculoIbsCbsSimplesNacional
    {
        /// <summary>
        /// Valor da operação sobre o qual as alíquotas são aplicadas
        /// (vProd - vDesc + vFrete + vSeg + vOutro), sem dedução de tributos e nunca negativo
        /// </summary>
        decimal ValorOperacao { get; }

        /// <summary>
        /// Alíquota efetiva do IBS no Simples Nacional (pIBSSN)
        /// </summary>
        decimal PercentualIbs { get; }

        /// <summary>
        /// Valor do IBS no Simples Nacional (vIBSSN), sem arredondamento
        /// </summary>
        decimal ValorIbs { get; }

        /// <summary>
        /// Alíquota efetiva da CBS no Simples Nacional (pCBSSN)
        /// </summary>
        decimal PercentualCbs { get; }

        /// <summary>
        /// Valor da CBS no Simples Nacional (vCBSSN), sem arredondamento
        /// </summary>
        decimal ValorCbs { get; }
    }
}
