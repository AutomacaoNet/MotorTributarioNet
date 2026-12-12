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
    /// Testes que garantem que a base de cálculo do IBS/CBS nunca é negativa
    /// </summary>
    public class CalculoBaseIbsCbsNaoNegativaTest
    {
        private static void VerificaResultado(Produto produto, decimal baseEsperada)
        {
            produto.QuantidadeProduto = 1.000m;
            produto.PercentualIbsUF = 0.10m;
            produto.PercentualIbsMunicipal = 0.10m;
            produto.PercentualCbs = 0.90m;

            var facade = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional);

            var ibs = facade.CalculaIbs();
            var ibsMunicipal = facade.CalculaIbsMunicipal();
            var cbs = facade.CalculaCbs();

            Assert.Equal(baseEsperada, ibs.BaseCalculo);
            Assert.Equal(baseEsperada, ibsMunicipal.BaseCalculo);
            Assert.Equal(baseEsperada, cbs.BaseCalculo);
            Assert.Equal(0.00m, ibs.Valor);
            Assert.Equal(0.00m, ibsMunicipal.Valor);
            Assert.Equal(0.00m, cbs.Valor);
        }

        [Fact]
        public void DescontoMaiorQueOValorDoProdutoZeraABase()
        {
            // Antes: base -50,00 e CBS -0,45
            VerificaResultado(new Produto { ValorProduto = 100.00m, Desconto = 150.00m }, 0.00m);
        }

        [Fact]
        public void DescontoIgualAoValorDoProdutoZeraABase()
        {
            VerificaResultado(new Produto { ValorProduto = 100.00m, Desconto = 100.00m }, 0.00m);
        }

        [Fact]
        public void BasePositivaMinimaEPreservada()
        {
            // Base 0,01: IBS e CBS arredondam para 0,00
            VerificaResultado(new Produto { ValorProduto = 100.00m, Desconto = 99.99m }, 0.01m);
        }

        [Fact]
        public void TributosRecalculadosAcimaDoValorDoProdutoZeramABase()
        {
            // 100 - ICMS 60 - PIS 25 - COFINS 25 = -10 -> 0
            VerificaResultado(new Produto
            {
                ValorProduto = 100.00m,
                PercentualIcms = 60.00m,
                PercentualPis = 25.00m,
                PercentualCofins = 25.00m
            }, 0.00m);
        }
    }
}
