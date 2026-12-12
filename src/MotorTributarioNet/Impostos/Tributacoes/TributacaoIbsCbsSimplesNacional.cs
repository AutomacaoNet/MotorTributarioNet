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

using System;
using MotorTributarioNet.Flags;
using MotorTributarioNet.Impostos.Implementacoes;

namespace MotorTributarioNet.Impostos.Tributacoes
{
    /// <summary>
    /// Classe para cálculo do IBS e da CBS do item no Simples Nacional (grupo gTribSN - NT 2026.005),
    /// para o optante que não optou pelo regime regular de IBS/CBS.
    /// Diferente do regime regular: a base é o valor da operação (sem dedução de ICMS, PIS, COFINS etc.),
    /// o IBS tem uma única parcela e não há redução de alíquota (a alíquota já vem efetiva).
    /// </summary>
    public class TributacaoIbsCbsSimplesNacional
    {
        private readonly ITributavel _tributavel;
        private readonly TipoDesconto _tipoDesconto;
        private readonly decimal _percentualIbs;
        private readonly decimal _percentualCbs;

        /// <param name="tributavel">Item da nota</param>
        /// <param name="tipoDesconto">Incondicional abate o desconto do valor da operação; condicional não</param>
        /// <param name="percentualIbs">Alíquota efetiva do IBS no Simples Nacional (pIBSSN)</param>
        /// <param name="percentualCbs">Alíquota efetiva da CBS no Simples Nacional (pCBSSN)</param>
        public TributacaoIbsCbsSimplesNacional(ITributavel tributavel, TipoDesconto tipoDesconto, decimal percentualIbs, decimal percentualCbs)
        {
            _tributavel = tributavel ?? throw new ArgumentNullException(nameof(tributavel));
            _tipoDesconto = tipoDesconto;
            _percentualIbs = percentualIbs;
            _percentualCbs = percentualCbs;
        }

        /// <summary>
        /// Calcula o IBS e a CBS do item no Simples Nacional
        /// </summary>
        public IResultadoCalculoIbsCbsSimplesNacional Calcula()
        {
            var valorOperacao = CalculaValorOperacao();

            // vIBSSN = valor da operação × pIBSSN ÷ 100
            var valorIbs = valorOperacao * _percentualIbs / 100;

            // vCBSSN = valor da operação × pCBSSN ÷ 100
            var valorCbs = valorOperacao * _percentualCbs / 100;

            return new ResultadoCalculoIbsCbsSimplesNacional(valorOperacao, _percentualIbs, valorIbs, _percentualCbs, valorCbs);
        }

        /// <summary>
        /// Composição do valor da operação: vProd - vDesc + vFrete + vSeg + vOutro.
        /// Único ponto que define a base do Simples Nacional (fonte: Guia de Cálculos RTC);
        /// se a composição mudar, basta alterar este método.
        /// </summary>
        private decimal CalculaValorOperacao()
        {
            // vProd: o valor da nota, quando informado via ITributavelIbsCbs; senão unitário × quantidade
            var valorProduto = (_tributavel as ITributavelIbsCbs)?.ValorProdutoInformado ??
                _tributavel.ValorProduto * _tributavel.QuantidadeProduto;

            var valorOperacao = valorProduto +
                _tributavel.Frete + _tributavel.Seguro + _tributavel.OutrasDespesas;

            // Desconto incondicional abate; condicional não
            if (_tipoDesconto == TipoDesconto.Incondicional)
                valorOperacao -= _tributavel.Desconto;

            // Não existe valor de operação negativo
            return valorOperacao < 0m ? 0m : valorOperacao;
        }
    }
}
