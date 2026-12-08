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

namespace MotorTributarioNet.Impostos.Implementacoes
{
    /// <summary>
    /// Implementação do resultado do cálculo do IBS e da CBS do item no Simples Nacional (NT 2026.005).
    /// Não arredonda: a aplicação escolhe o critério de arredondamento.
    /// </summary>
    public class ResultadoCalculoIbsCbsSimplesNacional : IResultadoCalculoIbsCbsSimplesNacional
    {
        public ResultadoCalculoIbsCbsSimplesNacional(decimal valorOperacao, decimal percentualIbs, decimal valorIbs, decimal percentualCbs, decimal valorCbs)
        {
            ValorOperacao = valorOperacao;
            PercentualIbs = percentualIbs;
            ValorIbs = valorIbs;
            PercentualCbs = percentualCbs;
            ValorCbs = valorCbs;
        }

        public decimal ValorOperacao { get; }
        public decimal PercentualIbs { get; }
        public decimal ValorIbs { get; }
        public decimal PercentualCbs { get; }
        public decimal ValorCbs { get; }
    }
}
