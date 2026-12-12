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

using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes do IBS e da CBS do item no Simples Nacional (grupo gTribSN - NT 2026.005)
    /// </summary>
    public class CalculoIbsCbsSimplesNacionalTest
    {
        private const decimal PercentualIbsSn = 0.0144m;
        private const decimal PercentualCbsSn = 1.2954m;

        [Fact]
        public void CalculoBasico()
        {
            var produto = new Produto { ValorProduto = 2000.00m, QuantidadeProduto = 1.000m };

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(2000.00m, resultado.ValorOperacao);
            Assert.Equal(0.0144m, resultado.PercentualIbs);
            Assert.Equal(0.288m, resultado.ValorIbs);
            Assert.Equal(1.2954m, resultado.PercentualCbs);
            Assert.Equal(25.908m, resultado.ValorCbs);
        }

        [Fact]
        public void DescontoIncondicionalAbateEFreteSoma()
        {
            var produto = new Produto { ValorProduto = 1000.00m, QuantidadeProduto = 1.000m, Desconto = 100.00m, Frete = 50.00m };

            var resultado = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(950.00m, resultado.ValorOperacao);
            Assert.Equal(0.1368m, resultado.ValorIbs);
            Assert.Equal(12.3063m, resultado.ValorCbs);
        }

        [Fact]
        public void SeguroEOutrasDespesasSomam()
        {
            var produto = new Produto { ValorProduto = 1000.00m, QuantidadeProduto = 1.000m, Seguro = 10.00m, OutrasDespesas = 20.00m };

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(1030.00m, resultado.ValorOperacao);
            Assert.Equal(0.14832m, resultado.ValorIbs);
            Assert.Equal(13.34262m, resultado.ValorCbs);
        }

        [Fact]
        public void AliquotaDoIbsZeroResultaEmIbsZero()
        {
            var produto = new Produto { ValorProduto = 2000.00m, QuantidadeProduto = 1.000m };

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaIbsCbsSimplesNacional(0m, PercentualCbsSn);

            Assert.Equal(2000.00m, resultado.ValorOperacao);
            Assert.Equal(0m, resultado.ValorIbs);
            Assert.Equal(25.908m, resultado.ValorCbs);
        }

        [Fact]
        public void IcmsPisCofinsNaoAlteramOResultado()
        {
            var produto = new ProdutoIbsCbs
            {
                ValorProduto = 2000.00m,
                QuantidadeProduto = 1.000m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m,
                ValorIcmsInformado = 360.00m,
                ValorPisInformado = 33.00m,
                ValorCofinsInformado = 152.00m
            };

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            // Nem por percentual nem informados: no Simples não há base expurgada
            Assert.Equal(2000.00m, resultado.ValorOperacao);
            Assert.Equal(0.288m, resultado.ValorIbs);
            Assert.Equal(25.908m, resultado.ValorCbs);
        }

        [Fact]
        public void ValorDaOperacaoNegativoViraZero()
        {
            var produto = new Produto { ValorProduto = 100.00m, QuantidadeProduto = 1.000m, Desconto = 150.00m };

            var resultado = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(0m, resultado.ValorOperacao);
            Assert.Equal(0m, resultado.ValorIbs);
            Assert.Equal(0m, resultado.ValorCbs);
        }

        [Fact]
        public void QuantidadeMultiplicaOValorDoProduto()
        {
            var produto = new Produto { ValorProduto = 10.00m, QuantidadeProduto = 3.000m, Frete = 5.00m };

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(35.00m, resultado.ValorOperacao);
            Assert.Equal(0.00504m, resultado.ValorIbs);
            Assert.Equal(0.45339m, resultado.ValorCbs);
        }

        [Fact]
        public void DescontoCondicionalNaoAbate()
        {
            var produto = new Produto { ValorProduto = 1000.00m, QuantidadeProduto = 1.000m, Desconto = 100.00m };

            var resultado = new FacadeCalculadoraTributacao(produto, TipoDesconto.Condincional).CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);

            Assert.Equal(1000.00m, resultado.ValorOperacao);
            Assert.Equal(0.144m, resultado.ValorIbs);
            Assert.Equal(12.954m, resultado.ValorCbs);
        }
    }
}
