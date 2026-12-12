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
using MotorTributarioNet.Impostos.CalulosDeBC;
using MotorTributarioNet.Impostos.Implementacoes;

namespace MotorTributarioNet.Impostos.Tributacoes
{
    /// <summary>
    /// Calcula o valor líquido do item (vProdLiq e vUnComLiq - NT 2026.008):
    /// tira do valor do produto os tributos que estão embutidos nele (ICMS próprio, PIS, COFINS e,
    /// em item de serviço, ISSQN).
    /// Dois critérios (<see cref="CriterioValorLiquido"/>): dedução integral (padrão), que tira todo o valor
    /// dos tributos, e rateio, que aplica ao produto o percentual que os tributos representam da operação.
    /// IPI, ICMS-ST, IBS e CBS não saem, porque são cobrados por fora. Na dedução integral, frete, seguro,
    /// outras despesas e desconto não alteram o valor líquido.
    /// Os tributos vêm dos valores informados em <see cref="ITributavelIbsCbs"/>; na falta deles, do recálculo.
    /// </summary>
    public class CalculoValorLiquido
    {
        private readonly ITributavel _tributavel;
        private readonly CalculaBaseCalculoIbsCbs _calculaBaseCalculoIbsCbs;
        private readonly CriterioValorLiquido _criterio;

        public CalculoValorLiquido(ITributavel tributavel, TipoDesconto tipoDesconto, CriterioValorLiquido criterio = CriterioValorLiquido.DeducaoIntegral)
        {
            _criterio = criterio;
            _tributavel = tributavel ?? throw new ArgumentNullException(nameof(tributavel));
            _calculaBaseCalculoIbsCbs = new CalculaBaseCalculoIbsCbs(_tributavel, tipoDesconto);
        }

        /// <summary>
        /// Calcula o valor líquido do item
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Quantidade do item zero ou negativa</exception>
        public IResultadoCalculoValorLiquido Calcula()
        {
            var quantidade = _tributavel.QuantidadeProduto;

            if (quantidade <= 0m)
                throw new ArgumentOutOfRangeException(nameof(_tributavel.QuantidadeProduto), quantidade,
                    "A quantidade do item (qCom) deve ser maior que zero para calcular o valor unitário líquido.");

            // vProd (o valor da nota, quando informado; senão unitário × quantidade)
            var valorProduto = _calculaBaseCalculoIbsCbs.ObterValorProduto();

            var valorTributos = CalculaTributosDeduzidos();

            if (_criterio == CriterioValorLiquido.Rateio)
                valorTributos = RateiaTributosPeloValorDaOperacao(valorProduto, valorTributos);

            // vProdLiq = vProd − tributos, nunca negativo
            var valorProdutoLiquido = valorProduto - valorTributos;
            if (valorProdutoLiquido < 0m)
                valorProdutoLiquido = 0m;

            return new ResultadoCalculoValorLiquido(valorTributos, valorProdutoLiquido, quantidade);
        }

        /// <summary>
        /// Critério do rateio: parcela dos tributos que cabe ao valor do produto.
        /// OPER = vProd − vDesc + vFrete + vSeg + vOutro; t_embutida = tributos ÷ OPER;
        /// tributo do produto = vProd × t_embutida (logo vProdLiq = vProd × (1 − t_embutida)).
        /// Com OPER zero ou negativa não há como ratear: devolve os tributos inteiros (dedução integral).
        /// </summary>
        private decimal RateiaTributosPeloValorDaOperacao(decimal valorProduto, decimal valorTributos)
        {
            var valorOperacao = valorProduto - _tributavel.Desconto +
                _tributavel.Frete + _tributavel.Seguro + _tributavel.OutrasDespesas;

            if (valorOperacao <= 0m)
                return valorTributos;

            var taxaEmbutida = valorTributos / valorOperacao;

            return valorProduto * taxaEmbutida;
        }

        /// <summary>
        /// Tributos embutidos no valor do produto: vICMS + vPIS + vCOFINS (+ vISSQN em serviço).
        /// São os mesmos valores deduzidos na base do IBS/CBS (informados ou recalculados).
        /// </summary>
        private decimal CalculaTributosDeduzidos()
        {
            return _calculaBaseCalculoIbsCbs.CalcularValorIcms() +
                   _calculaBaseCalculoIbsCbs.CalcularValorPis() +
                   _calculaBaseCalculoIbsCbs.CalcularValorCofins() +
                   _calculaBaseCalculoIbsCbs.CalcularValorIssqn();
        }
    }
}
