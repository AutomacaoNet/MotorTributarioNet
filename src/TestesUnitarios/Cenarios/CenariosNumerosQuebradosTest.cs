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
using System.Globalization;
using System.Linq;
using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios.Cenarios
{
    /// <summary>
    /// Cenários com números quebrados: preço unitário e quantidade com 4 e com 6 casas decimais
    /// (fio vendido por metro, combustível por litro, parafuso por unidade, areia por m³).
    /// Servem para conferir que nada quebra e para deixar visível ONDE o arredondamento acontece.
    ///
    /// O que vale saber antes de ler:
    /// - O motor calcula vProd = preço unitário × quantidade com TODAS as casas (não arredonda a 2).
    /// - No regime normal, ICMS, PIS e COFINS recalculados já saem arredondados a 2 casas (bancário).
    /// - "BaseCalculo" e "Valor" de IBS/CBS saem a 2 casas (bancário); as propriedades
    ///   "SemArredondamento" trazem o número cheio.
    /// - No Simples Nacional nada é arredondado pelo motor.
    /// </summary>
    public class CenariosNumerosQuebradosTest
    {
        private static decimal D(string valor)
        {
            return decimal.Parse(valor, CultureInfo.InvariantCulture);
        }

        private static decimal Arredonda(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// REGIME NORMAL - itens fracionados, com ICMS 18%, PIS 1,65% e COFINS 7,60% recalculados pelo motor.
        /// IBS UF 0,10% e CBS 0,90%.
        ///
        ///   Item (preço × quantidade)                     vProd cheio         ICMS    PIS    COFINS  Base cheia         Base    IBS    CBS
        ///   fio 3,4567 × 12,3456 m (4 casas)              42,67503552         7,68    0,70    3,24   31,05503552        31,06   0,03   0,28
        ///   gasolina 5,8990 × 37,4130 L (4 casas)         220,699287         39,73    3,64   16,77   160,559287        160,56   0,16   1,45
        ///   parafuso 0,123456 × 1.234,567891 (6 casas)    152,414813551296   27,43    2,51   11,58   110,894813551296  110,89   0,11   1,00
        ///   areia 142,857143 × 0,375125 m³ (6 casas)      53,589285767875     9,65    0,88    4,07   38,989285767875    38,99   0,04   0,35
        ///   arruela 0,0123 × 99.999,9999 (4 casas)        1.229,99999877    221,40   20,29   93,48   894,82999877      894,83   0,89   8,05
        /// </summary>
        [Theory]
        [InlineData("3.4567", "12.3456", "31.05503552", "31.06", "0.03", "0.28")]
        [InlineData("5.8990", "37.4130", "160.559287", "160.56", "0.16", "1.45")]
        [InlineData("0.123456", "1234.567891", "110.894813551296", "110.89", "0.11", "1.00")]
        [InlineData("142.857143", "0.375125", "38.989285767875", "38.99", "0.04", "0.35")]
        [InlineData("0.0123", "99999.9999", "894.82999877", "894.83", "0.89", "8.05")]
        public void RegimeNormal_ItensFracionadosComTributosRecalculados(string preco, string quantidade,
            string baseCheia, string baseArredondada, string ibs, string cbs)
        {
            var item = new Produto
            {
                ValorProduto = D(preco),
                QuantidadeProduto = D(quantidade),
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m
            };

            var facade = new FacadeCalculadoraTributacao(item);
            var resultadoIbs = facade.CalculaIbs();
            var resultadoCbs = facade.CalculaCbs();

            Assert.Equal(D(baseCheia), resultadoIbs.BaseCalculoSemArredondamento);
            Assert.Equal(D(baseArredondada), resultadoIbs.BaseCalculo);
            Assert.Equal(D(baseArredondada), resultadoCbs.BaseCalculo);
            Assert.Equal(D(ibs), resultadoIbs.Valor);
            Assert.Equal(D(cbs), resultadoCbs.Valor);

            // O valor cheio é sempre base cheia × alíquota, sem perda
            Assert.Equal(D(baseCheia) * 0.10m / 100, resultadoIbs.ValorSemArredondamento);
            Assert.Equal(D(baseCheia) * 0.90m / 100, resultadoCbs.ValorSemArredondamento);
        }

        /// <summary>
        /// REGIME NORMAL - tributos informados também com casas quebradas (a aplicação calcula com mais casas).
        ///
        ///   Gasolina 5,8990 × 37,4130 L = 220,699287; a aplicação informa ICMS 39,725872, PIS 3,641538 e COFINS 16,773146.
        ///   Base cheia: 220,699287 − 39,725872 − 3,641538 − 16,773146 = 160,558731 -> 160,56
        ///   CBS 0,90% = 1,445028579 -> 1,45
        /// </summary>
        [Fact]
        public void RegimeNormal_TributosInformadosComSeisCasas()
        {
            var gasolina = new ProdutoIbsCbs
            {
                ValorProduto = 5.8990m,
                QuantidadeProduto = 37.4130m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 39.725872m,
                ValorPisInformado = 3.641538m,
                ValorCofinsInformado = 16.773146m
            };

            var cbs = new FacadeCalculadoraTributacao(gasolina).CalculaCbs();

            Assert.Equal(160.558731m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(160.56m, cbs.BaseCalculo);
            Assert.Equal(1.445028579m, cbs.ValorSemArredondamento);
            Assert.Equal(1.45m, cbs.Valor);
        }

        /// <summary>
        /// SIMPLES NACIONAL - os mesmos itens fracionados. pIBSSN 0,0144 e pCBSSN 1,2954.
        /// O motor devolve tudo cheio; a coluna "XML" é o arredondamento a 2 casas feito pela aplicação.
        ///
        ///   Item                                   Operação cheia      vCBSSN cheio             XML    vIBSSN cheio             XML
        ///   fio 3,4567 × 12,3456                   42,67503552         0,55281241012608         0,55   0,00614520511488         0,01
        ///   gasolina 5,8990 × 37,4130              220,699287          2,858938563798           2,86   0,031780697328           0,03
        ///   parafuso 0,123456 × 1.234,567891       152,414813551296    1,974381494743488384     1,97   0,021947733151386624     0,02
        ///   areia 142,857143 × 0,375125            53,589285767875     0,69419560783705275      0,69   0,007716857150574        0,01
        /// </summary>
        [Theory]
        [InlineData("3.4567", "12.3456", "42.67503552", "0.55281241012608", "0.55", "0.00614520511488", "0.01")]
        [InlineData("5.8990", "37.4130", "220.699287", "2.858938563798", "2.86", "0.031780697328", "0.03")]
        [InlineData("0.123456", "1234.567891", "152.414813551296", "1.974381494743488384", "1.97", "0.021947733151386624", "0.02")]
        [InlineData("142.857143", "0.375125", "53.589285767875", "0.69419560783705275", "0.69", "0.007716857150574", "0.01")]
        public void SimplesNacional_ItensFracionados(string preco, string quantidade, string operacao,
            string cbsCheia, string cbsXml, string ibsCheio, string ibsXml)
        {
            var item = new Produto { ValorProduto = D(preco), QuantidadeProduto = D(quantidade) };

            var resultado = new FacadeCalculadoraTributacao(item).CalculaIbsCbsSimplesNacional(percentualIbs: 0.0144m, percentualCbs: 1.2954m);

            Assert.Equal(D(operacao), resultado.ValorOperacao);
            Assert.Equal(D(cbsCheia), resultado.ValorCbs);
            Assert.Equal(D(ibsCheio), resultado.ValorIbs);
            Assert.Equal(D(cbsXml), Arredonda(resultado.ValorCbs));
            Assert.Equal(D(ibsXml), Arredonda(resultado.ValorIbs));
        }

        /// <summary>
        /// VALOR LÍQUIDO - itens fracionados, tributos recalculados (ICMS 18%, PIS 1,65%, COFINS 7,60%).
        /// O unitário líquido sai com 10 casas e o par sempre fecha na conferência da SEFAZ
        /// (|vProdLiq − vUnComLiq × qCom| ≤ 0,01), mesmo com quantidade de 6 casas.
        ///
        ///   Item                                   vProdLiq   vUnComLiq
        ///   fio 3,4567 × 12,3456                      31,06   2,5154739762
        ///   gasolina 5,8990 × 37,4130                160,56   4,2915373533
        ///   parafuso 0,123456 × 1.234,567891         110,89   0,0898247997
        ///   areia 142,857143 × 0,375125               38,99   103,9367831200
        ///   arruela 0,0123 × 99.999,9999             894,83   0,0089483000
        /// </summary>
        [Theory]
        [InlineData("3.4567", "12.3456", "31.06", "2.5154739762")]
        [InlineData("5.8990", "37.4130", "160.56", "4.2915373533")]
        [InlineData("0.123456", "1234.567891", "110.89", "0.0898247997")]
        [InlineData("142.857143", "0.375125", "38.99", "103.9367831200")]
        [InlineData("0.0123", "99999.9999", "894.83", "0.0089483000")]
        public void ValorLiquido_ItensFracionados(string preco, string quantidade, string valorLiquido, string valorUnitario)
        {
            var item = new Produto
            {
                ValorProduto = D(preco),
                QuantidadeProduto = D(quantidade),
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m
            };

            var facade = new FacadeCalculadoraTributacao(item);
            var integral = facade.CalculaValorLiquido();
            var rateio = facade.CalculaValorLiquido(CriterioValorLiquido.Rateio);

            Assert.Equal(D(valorLiquido), integral.ValorProdutoLiquido);
            Assert.Equal(D(valorUnitario), integral.ValorUnitarioLiquido);
            Assert.True(integral.ConfereComValorUnitario);

            // Sem desconto e sem frete, o rateio chega ao mesmo par (a 2 e a 10 casas)
            Assert.Equal(integral.ValorProdutoLiquido, rateio.ValorProdutoLiquido);
            Assert.Equal(integral.ValorUnitarioLiquido, rateio.ValorUnitarioLiquido);
            Assert.True(rateio.ConfereComValorUnitario);
        }

        /// <summary>
        /// VALOR LÍQUIDO - quantidade minúscula (0,000001) e preço alto: nada estoura e o par fecha.
        /// 1.999,999999 × 0,000001 = 0,001999999999 -> vProdLiq 0,00; unitário 1.999,999999
        /// </summary>
        [Fact]
        public void ValorLiquido_QuantidadeMinuscula()
        {
            var item = new Produto { ValorProduto = 1999.999999m, QuantidadeProduto = 0.000001m };

            var resultado = new FacadeCalculadoraTributacao(item).CalculaValorLiquido();

            Assert.Equal(0.00m, resultado.ValorProdutoLiquido);
            Assert.Equal(1999.999999m, resultado.ValorUnitarioLiquido);
            Assert.True(resultado.ConfereComValorUnitario);
        }

        /// <summary>
        /// ATENÇÃO 1 - base terminando exatamente em meio centavo.
        ///
        /// 2,0250 × 5 = 10,125. "BaseCalculo" usa arredondamento bancário (meio vai para o par): 10,12.
        /// Pelo arredondamento comum seria 10,13. É o comportamento que o motor sempre teve (não foi alterado);
        /// quem precisa do outro critério parte de "BaseCalculoSemArredondamento".
        /// </summary>
        [Fact]
        public void Atencao_BaseEmMeioCentavoUsaArredondamentoBancario()
        {
            var item = new Produto { ValorProduto = 2.0250m, QuantidadeProduto = 5m, PercentualCbs = 0.90m };

            var cbs = new FacadeCalculadoraTributacao(item).CalculaCbs();

            Assert.Equal(10.125m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(10.12m, cbs.BaseCalculo);
            Assert.Equal(10.13m, Arredonda(cbs.BaseCalculoSemArredondamento));
        }

        /// <summary>
        /// ATENÇÃO 2 - o motor NÃO arredonda o vProd a 2 casas antes de calcular.
        ///
        /// Na nota, vProd vai com 2 casas. O motor usa preço × quantidade com todas as casas.
        /// Quase sempre dá o mesmo centavo; em alguns itens fracionados, não:
        ///
        ///   1,7187 × 44,9308 = 77,22256596 (na nota: vProd 77,22), CBS 0,90%, sem tributos a deduzir
        ///   motor:              77,22256596 × 0,90% = 0,69500309 -> 0,70
        ///   a partir da nota:   77,22       × 0,90% = 0,69498    -> 0,69
        ///
        /// Para o tributo bater com o vProd da nota, a aplicação informa o valor da nota em
        /// ITributavelIbsCbs.ValorProdutoInformado (77,22), mantendo preço e quantidade originais.
        /// </summary>
        [Fact]
        public void Atencao_RegimeNormal_ValorDoProdutoNaoEArredondadoAntesDoCalculo()
        {
            var comoCadastrado = new Produto { ValorProduto = 1.7187m, QuantidadeProduto = 44.9308m, PercentualCbs = 0.90m };
            var comoNaNota = new ProdutoIbsCbs { ValorProduto = 1.7187m, QuantidadeProduto = 44.9308m, PercentualCbs = 0.90m, ValorProdutoInformado = 77.22m };

            var cbsCadastrado = new FacadeCalculadoraTributacao(comoCadastrado).CalculaCbs();
            var cbsNota = new FacadeCalculadoraTributacao(comoNaNota).CalculaCbs();

            Assert.Equal(77.22256596m, cbsCadastrado.BaseCalculoSemArredondamento);
            Assert.Equal(77.22m, cbsCadastrado.BaseCalculo);
            Assert.Equal(0.70m, cbsCadastrado.Valor);

            Assert.Equal(77.22m, cbsNota.BaseCalculoSemArredondamento);
            Assert.Equal(77.22m, cbsNota.BaseCalculo);
            Assert.Equal(0.69m, cbsNota.Valor);
        }

        /// <summary>
        /// ATENÇÃO 3 - o mesmo efeito no Simples Nacional.
        ///
        ///   12,7073 × 1,1241 = 14,28427593 (na nota: vProd 14,28), pCBSSN 1,2954
        ///   motor:            14,28427593 × 1,2954% = 0,18503851 -> 0,19
        ///   a partir da nota: 14,28       × 1,2954% = 0,18498312 -> 0,18
        ///
        /// Informando ITributavelIbsCbs.ValorProdutoInformado (14,28), o valor da operação é o da nota.
        /// </summary>
        [Fact]
        public void Atencao_SimplesNacional_ValorDaOperacaoNaoEArredondadoAntesDoCalculo()
        {
            var comoCadastrado = new Produto { ValorProduto = 12.7073m, QuantidadeProduto = 1.1241m };
            var comoNaNota = new ProdutoIbsCbs { ValorProduto = 12.7073m, QuantidadeProduto = 1.1241m, ValorProdutoInformado = 14.28m };

            var cadastrado = new FacadeCalculadoraTributacao(comoCadastrado).CalculaIbsCbsSimplesNacional(0.0144m, 1.2954m);
            var nota = new FacadeCalculadoraTributacao(comoNaNota).CalculaIbsCbsSimplesNacional(0.0144m, 1.2954m);

            Assert.Equal(14.28427593m, cadastrado.ValorOperacao);
            Assert.Equal(0.19m, Arredonda(cadastrado.ValorCbs));

            Assert.Equal(14.28m, nota.ValorOperacao);
            Assert.Equal(0.18m, Arredonda(nota.ValorCbs));
        }

        /// <summary>
        /// NOTA COM VÁRIOS ITENS FRACIONADOS (Simples) - o total é a soma dos itens arredondados.
        ///
        ///   Item                              vCBSSN XML
        ///   fio 3,4567 × 12,3456                    0,55
        ///   gasolina 5,8990 × 37,4130               2,86
        ///   parafuso 0,123456 × 1.234,567891        1,97
        ///   areia 142,857143 × 0,375125             0,69
        ///   Total da nota                           6,07
        ///
        /// Somando os valores cheios e arredondando só no fim daria 6,08: um centavo de diferença.
        /// </summary>
        [Fact]
        public void SimplesNacional_TotalDaNotaComItensFracionados()
        {
            var itens = new[]
            {
                new Produto { ValorProduto = 3.4567m, QuantidadeProduto = 12.3456m },
                new Produto { ValorProduto = 5.8990m, QuantidadeProduto = 37.4130m },
                new Produto { ValorProduto = 0.123456m, QuantidadeProduto = 1234.567891m },
                new Produto { ValorProduto = 142.857143m, QuantidadeProduto = 0.375125m }
            };

            var resultados = itens
                .Select(item => new FacadeCalculadoraTributacao(item).CalculaIbsCbsSimplesNacional(0.0144m, 1.2954m))
                .ToList();

            Assert.Equal(6.07m, resultados.Sum(r => Arredonda(r.ValorCbs)));
            Assert.Equal(6.08m, Arredonda(resultados.Sum(r => r.ValorCbs)));
        }
    }
}
