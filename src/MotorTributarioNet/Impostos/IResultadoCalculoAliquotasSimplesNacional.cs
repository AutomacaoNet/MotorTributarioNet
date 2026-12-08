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
    /// Interface para resultado do cálculo das alíquotas de IBS e CBS do Simples Nacional
    /// a partir do faturamento (RBT12) - NT 2026.005
    /// </summary>
    public interface IResultadoCalculoAliquotasSimplesNacional
    {
        /// <summary>
        /// Alíquota efetiva do Simples Nacional, em percentual e sem arredondamento:
        /// (RBT12 × alíquota nominal − parcela a deduzir) ÷ RBT12
        /// </summary>
        decimal PercentualAliquotaEfetiva { get; }

        /// <summary>
        /// Alíquota do IBS no Simples Nacional (pIBSSN), arredondada a 4 casas (meio para cima),
        /// que é o máximo aceito pelo schema da NF-e
        /// </summary>
        decimal PercentualIbs { get; }

        /// <summary>
        /// Alíquota da CBS no Simples Nacional (pCBSSN), arredondada a 4 casas (meio para cima),
        /// que é o máximo aceito pelo schema da NF-e
        /// </summary>
        decimal PercentualCbs { get; }
    }
}
