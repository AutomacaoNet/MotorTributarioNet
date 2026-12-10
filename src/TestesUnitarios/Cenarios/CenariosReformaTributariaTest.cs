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
using System.Linq;
using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using MotorTributarioNet.Impostos.Tributacoes;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios.Cenarios
{
    /// <summary>
    /// Cenários completos da Reforma Tributária, contados como histórias de empresas, para servir de
    /// exemplo de uso do motor. Cada teste descreve a empresa, a venda e a conta passo a passo.
    ///
    /// ATENÇÃO - números ilustrativos:
    /// - Alíquotas de teste de 2026 no regime regular: IBS UF 0,10%, IBS Municipal 0% e CBS 0,90%.
    /// - Faixas do Simples (alíquota nominal e parcela a deduzir) e repartição do DAS para IBS/CBS
    ///   (0,17% e 15,33%) são exemplos: o motor não guarda essas tabelas, quem chama informa.
    /// </summary>
    public class CenariosReformaTributariaTest
    {
        // Repartição ilustrativa do DAS: fatia que cabe ao IBS e à CBS na faixa
        private const decimal ReparticaoIbs = 0.17m;
        private const decimal ReparticaoCbs = 15.33m;

        private static decimal Arredonda(decimal valor)
        {
            // Critério escolhido pela aplicação para o XML (o motor devolve o valor cheio no Simples)
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        #region Simples Nacional (grupo gTribSN - NT 2026.005)

        /// <summary>
        /// FARMÁCIA DO SIMPLES NACIONAL - venda de balcão (NFC-e).
        ///
        /// A farmácia faturou R$ 1.000.000,00 nos últimos 12 meses (RBT12). Na faixa dela a alíquota
        /// nominal é 10,70% e a parcela a deduzir é R$ 22.500,00.
        ///
        /// Passo 1 - alíquotas do mês (tarefa 08):
        ///   efetiva = (1.000.000 × 10,70% − 22.500) ÷ 1.000.000 = 8,45%
        ///   pCBSSN  = 8,45 × 15,33% = 1,295385 -> 1,2954
        ///   pIBSSN  = 8,45 × 0,17%  = 0,014365 -> 0,0144
        ///
        /// Passo 2 - item (tarefa 07): 2 caixas de dipirona a R$ 12,50, desconto de R$ 2,50 no caixa.
        ///   valor da operação = 25,00 − 2,50 = 22,50   (não se tira ICMS, PIS nem COFINS)
        ///   vCBSSN = 22,50 × 1,2954% = 0,291465 -> 0,29 no XML
        ///   vIBSSN = 22,50 × 0,0144% = 0,00324  -> 0,00 no XML
        /// </summary>
        [Fact]
        public void FarmaciaDoSimples_VendaDeBalcao()
        {
            var aliquotas = new CalculoAliquotasSimplesNacional(
                receitaBrutaDozeMeses: 1000000.00m,
                percentualAliquotaNominal: 10.70m,
                valorParcelaADeduzir: 22500.00m,
                percentualReparticaoIbs: ReparticaoIbs,
                percentualReparticaoCbs: ReparticaoCbs).Calcula();

            Assert.Equal(8.45m, aliquotas.PercentualAliquotaEfetiva);
            Assert.Equal(1.2954m, aliquotas.PercentualCbs);
            Assert.Equal(0.0144m, aliquotas.PercentualIbs);

            var dipirona = new Produto
            {
                Csosn = MotorTributarioNet.Flags.Csosn.Csosn500, // medicamento com ICMS-ST já retido
                ValorProduto = 12.50m,
                QuantidadeProduto = 2m,
                Desconto = 2.50m
            };

            var resultado = new FacadeCalculadoraTributacao(dipirona, TipoDesconto.Incondicional)
                .CalculaIbsCbsSimplesNacional(aliquotas.PercentualIbs, aliquotas.PercentualCbs);

            Assert.Equal(22.50m, resultado.ValorOperacao);
            Assert.Equal(0.291465m, resultado.ValorCbs);
            Assert.Equal(0.00324m, resultado.ValorIbs);

            // O que vai no XML (2 casas)
            Assert.Equal(0.29m, Arredonda(resultado.ValorCbs));
            Assert.Equal(0.00m, Arredonda(resultado.ValorIbs));
        }

        /// <summary>
        /// FARMÁCIA DO SIMPLES NACIONAL - cupom com três itens e os totais da nota.
        ///
        /// A SEFAZ confere que o total da nota é a SOMA DOS ITENS já arredondados (rejeições 1277 e 1284).
        /// Por isso arredonda-se item a item e depois soma-se; calcular sobre o total do cupom dá outro número.
        ///
        ///   Item                         Operação   vCBSSN (cheio -> XML)   vIBSSN (cheio -> XML)
        ///   2 dipirona 12,50 (−2,50)        22,50   0,291465   -> 0,29      0,00324    -> 0,00
        ///   1 protetor solar 89,90          89,90   1,16456460 -> 1,16      0,0129456  -> 0,01
        ///   3 sabonete 7,99                 23,97   0,31050738 -> 0,31      0,00345168 -> 0,00
        ///   Total da nota (soma dos itens) 136,37                 1,76                    0,01
        ///
        /// Se o IBS fosse calculado sobre o total do cupom: 136,37 × 0,0144% = 0,0196 -> 0,02 (errado: a nota rejeita).
        /// </summary>
        [Fact]
        public void FarmaciaDoSimples_CupomComTresItensETotaisDaNota()
        {
            const decimal pIbsSn = 0.0144m;
            const decimal pCbsSn = 1.2954m;

            var itens = new[]
            {
                new Produto { ValorProduto = 12.50m, QuantidadeProduto = 2m, Desconto = 2.50m },
                new Produto { ValorProduto = 89.90m, QuantidadeProduto = 1m },
                new Produto { ValorProduto = 7.99m, QuantidadeProduto = 3m }
            };

            var resultados = itens
                .Select(item => new FacadeCalculadoraTributacao(item, TipoDesconto.Incondicional).CalculaIbsCbsSimplesNacional(pIbsSn, pCbsSn))
                .ToList();

            Assert.Equal(new[] { 0.29m, 1.16m, 0.31m }, resultados.Select(r => Arredonda(r.ValorCbs)).ToArray());
            Assert.Equal(new[] { 0.00m, 0.01m, 0.00m }, resultados.Select(r => Arredonda(r.ValorIbs)).ToArray());

            // Totais da nota = soma dos itens arredondados
            Assert.Equal(136.37m, resultados.Sum(r => r.ValorOperacao));
            Assert.Equal(1.76m, resultados.Sum(r => Arredonda(r.ValorCbs)));
            Assert.Equal(0.01m, resultados.Sum(r => Arredonda(r.ValorIbs)));

            // Arredondar só no fim daria outro total de IBS
            Assert.Equal(0.02m, Arredonda(resultados.Sum(r => r.ValorIbs)));
        }

        /// <summary>
        /// FARMÁCIA DO SIMPLES QUE PASSOU DO SUBLIMITE DE RECEITA (CRT 2).
        ///
        /// Acima do sublimite o ICMS/ISS (e o IBS) saem do DAS: no grupo do Simples só a CBS é informada.
        /// A aplicação passa alíquota de IBS zero e o motor devolve vIBSSN zero, sem erro.
        ///
        ///   Venda de R$ 200,00: vCBSSN = 200 × 1,2954% = 2,5908 -> 2,59; vIBSSN = 0
        /// </summary>
        [Fact]
        public void FarmaciaDoSimples_AcimaDoSublimite_SoCbsNoGrupo()
        {
            var item = new Produto { ValorProduto = 200.00m, QuantidadeProduto = 1m };

            var resultado = new FacadeCalculadoraTributacao(item).CalculaIbsCbsSimplesNacional(percentualIbs: 0m, percentualCbs: 1.2954m);

            Assert.Equal(0m, resultado.ValorIbs);
            Assert.Equal(2.5908m, resultado.ValorCbs);
            Assert.Equal(2.59m, Arredonda(resultado.ValorCbs));
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO SIMPLES NACIONAL - loja pequena, entrega com frete (NF-e).
        ///
        /// A loja faturou R$ 180.000,00 em 12 meses: primeira faixa, nominal 4,00%, sem parcela a deduzir.
        ///
        /// Passo 1 - alíquotas: efetiva = 4,00%; pCBSSN = 4 × 15,33% = 0,6132; pIBSSN = 4 × 0,17% = 0,0068
        ///
        /// Passo 2 - item: 50 sacos de cimento a R$ 38,90 = 1.945,00, mais R$ 80,00 de frete.
        ///   valor da operação = 1.945,00 + 80,00 = 2.025,00   (o frete entra)
        ///   vCBSSN = 2.025 × 0,6132% = 12,4173 -> 12,42
        ///   vIBSSN = 2.025 × 0,0068% = 0,1377  -> 0,14
        ///
        /// O cimento tem ICMS-ST e a loja tem percentual de ICMS no cadastro: nada disso mexe no resultado,
        /// porque no Simples a base é o valor da operação.
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoDoSimples_CimentoComFrete()
        {
            var aliquotas = new CalculoAliquotasSimplesNacional(180000.00m, 4.00m, 0m, ReparticaoIbs, ReparticaoCbs).Calcula();

            Assert.Equal(4.00m, aliquotas.PercentualAliquotaEfetiva);
            Assert.Equal(0.6132m, aliquotas.PercentualCbs);
            Assert.Equal(0.0068m, aliquotas.PercentualIbs);

            var cimento = new Produto
            {
                Csosn = MotorTributarioNet.Flags.Csosn.Csosn500,
                ValorProduto = 38.90m,
                QuantidadeProduto = 50m,
                Frete = 80.00m,
                PercentualIcms = 18.00m,   // cadastro do produto: não interfere
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m
            };

            var resultado = new FacadeCalculadoraTributacao(cimento)
                .CalculaIbsCbsSimplesNacional(aliquotas.PercentualIbs, aliquotas.PercentualCbs);

            Assert.Equal(2025.00m, resultado.ValorOperacao);
            Assert.Equal(12.4173m, resultado.ValorCbs);
            Assert.Equal(0.1377m, resultado.ValorIbs);
            Assert.Equal(12.42m, Arredonda(resultado.ValorCbs));
            Assert.Equal(0.14m, Arredonda(resultado.ValorIbs));
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO SIMPLES QUE OPTOU PELO REGIME REGULAR DE IBS/CBS.
        ///
        /// Quem opta pelo regime regular NÃO usa o grupo do Simples: usa o cálculo normal (gIBSUF/gIBSMun/gCBS),
        /// com a base expurgada. Só que a nota dele (CSOSN 102) não destaca ICMS, PIS nem COFINS.
        ///
        /// Por isso a aplicação informa os três como ZERO (tarefa 01). Sem informar, o motor recalcularia
        /// o ICMS pelos 18% do cadastro e tiraria R$ 180,00 que não existem na nota.
        ///
        ///   Venda de R$ 1.000,00 em pisos:
        ///   informando zero -> base 1.000,00; IBS UF 1,00; CBS 9,00   (certo)
        ///   sem informar    -> base   820,00; IBS UF 0,82; CBS 7,38   (errado)
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoDoSimples_OptantePeloRegimeRegular()
        {
            var pisoInformando = new ProdutoIbsCbs
            {
                Csosn = MotorTributarioNet.Flags.Csosn.Csosn102,
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 0m,
                ValorPisInformado = 0m,
                ValorCofinsInformado = 0m
            };

            var facade = new FacadeCalculadoraTributacao(pisoInformando);
            Assert.Equal(1000.00m, facade.CalculaIbs().BaseCalculo);
            Assert.Equal(1.00m, facade.CalculaIbs().Valor);
            Assert.Equal(9.00m, facade.CalculaCbs().Valor);

            // O mesmo item sem os valores informados: o motor desconta um ICMS que a nota não tem
            var pisoSemInformar = new Produto
            {
                Csosn = MotorTributarioNet.Flags.Csosn.Csosn102,
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m
            };

            Assert.Equal(820.00m, new FacadeCalculadoraTributacao(pisoSemInformar).CalculaCbs().BaseCalculo);
        }

        #endregion

        #region Regime normal (gIBSUF / gIBSMun / gCBS) e valor líquido (NT 2026.008)

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - venda interna tributada (CST 00), com frete e desconto.
        ///
        /// 50 sacos de argamassa a R$ 38,90 = 1.945,00; frete 80,00; desconto 25,00 -> operação de 2.000,00.
        /// A nota destaca: ICMS 18% = 360,00; PIS 1,65% = 33,00; COFINS 7,60% = 152,00.
        ///
        /// Base do IBS/CBS (expurgada):
        ///   1.945,00 + 80,00 − 25,00 − 360,00 − 33,00 − 152,00 = 1.455,00
        ///   IBS UF = 1.455 × 0,10% = 1,455  -> 1,46
        ///   CBS    = 1.455 × 0,90% = 13,095 -> 13,10
        ///
        /// Valor líquido do item (preço sem tributos), nos dois critérios:
        ///   dedução integral: 1.945,00 − 545,00 = 1.400,00; unitário 28,00
        ///   rateio: tributos são 545 ÷ 2.000 = 27,25% da operação;
        ///           1.945,00 × (1 − 27,25%) = 1.414,9875 -> 1.414,99; unitário 28,29975
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoRegimeNormal_VendaInternaComFreteEDesconto()
        {
            var argamassa = new ProdutoIbsCbs
            {
                Cst = MotorTributarioNet.Flags.Cst.Cst00,
                ValorProduto = 38.90m,
                QuantidadeProduto = 50m,
                Frete = 80.00m,
                Desconto = 25.00m,
                PercentualIbsUF = 0.10m,
                PercentualIbsMunicipal = 0m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 360.00m,
                ValorPisInformado = 33.00m,
                ValorCofinsInformado = 152.00m
            };

            var facade = new FacadeCalculadoraTributacao(argamassa, TipoDesconto.Incondicional);

            var ibs = facade.CalculaIbs();
            var cbs = facade.CalculaCbs();
            Assert.Equal(1455.00m, ibs.BaseCalculo);
            Assert.Equal(1.46m, ibs.Valor);
            Assert.Equal(1.455m, ibs.ValorSemArredondamento);
            Assert.Equal(0.00m, facade.CalculaIbsMunicipal().Valor);
            Assert.Equal(13.10m, cbs.Valor);
            Assert.Equal(13.095m, cbs.ValorSemArredondamento);

            var liquidoIntegral = facade.CalculaValorLiquido();
            Assert.Equal(1400.00m, liquidoIntegral.ValorProdutoLiquido);
            Assert.Equal(28.00m, liquidoIntegral.ValorUnitarioLiquido);
            Assert.True(liquidoIntegral.ConfereComValorUnitario);

            var liquidoRateio = facade.CalculaValorLiquido(CriterioValorLiquido.Rateio);
            Assert.Equal(1414.99m, liquidoRateio.ValorProdutoLiquido);
            Assert.Equal(28.29975m, liquidoRateio.ValorUnitarioLiquido);
            Assert.True(liquidoRateio.ConfereComValorUnitario);
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - cimento com ICMS-ST já retido (CST 60).
        ///
        /// O ICMS do cimento foi recolhido pela fábrica. A nota da loja NÃO destaca ICMS próprio,
        /// mas o cadastro do produto tem 18%. PIS e COFINS são destacados normalmente.
        ///
        ///   Venda de R$ 1.000,00; a nota destaca ICMS 0,00, PIS 16,50 e COFINS 76,00.
        ///   Base correta: 1.000,00 − 0 − 16,50 − 76,00 = 907,50 -> IBS UF 0,91; CBS 8,17
        ///
        /// Sem informar o ICMS zero, o motor tiraria 180,00 e a base cairia para 727,50.
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoRegimeNormal_CimentoComIcmsStJaRetido()
        {
            var cimento = new ProdutoIbsCbs
            {
                Cst = MotorTributarioNet.Flags.Cst.Cst60,
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 0m   // só o ICMS é informado; PIS e COFINS o motor recalcula
            };

            var facade = new FacadeCalculadoraTributacao(cimento);
            Assert.Equal(907.50m, facade.CalculaCbs().BaseCalculo);
            Assert.Equal(0.91m, facade.CalculaIbs().Valor);
            Assert.Equal(8.17m, facade.CalculaCbs().Valor);

            cimento.ValorIcmsInformado = null; // nulo = não informado: volta ao recálculo pelos 18%
            Assert.Equal(727.50m, facade.CalculaCbs().BaseCalculo);
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - venda interestadual a consumidor final (DIFAL).
        ///
        /// Porcelanato de R$ 1.000,00 vendido para pessoa física de outro estado.
        /// A nota destaca: ICMS interestadual 12% = 120,00; ICMS da UF de destino (DIFAL) 60,00;
        /// FCP da UF de destino 20,00; PIS 16,50; COFINS 76,00.
        ///
        ///   Base: 1.000,00 − 120,00 − 60,00 − 20,00 − 16,50 − 76,00 = 707,50
        ///   IBS UF = 0,7075 -> 0,71; CBS = 6,3675 -> 6,37
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoRegimeNormal_VendaInterestadualAConsumidorFinal()
        {
            var porcelanato = new ProdutoIbsCbs
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 120.00m,
                ValorIcmsUfDestinoInformado = 60.00m,
                ValorFcpUfDestinoInformado = 20.00m,
                ValorPisInformado = 16.50m,
                ValorCofinsInformado = 76.00m
            };

            var facade = new FacadeCalculadoraTributacao(porcelanato);
            Assert.Equal(707.50m, facade.CalculaCbs().BaseCalculo);
            Assert.Equal(0.71m, facade.CalculaIbs().Valor);
            Assert.Equal(6.37m, facade.CalculaCbs().Valor);
        }

        /// <summary>
        /// FARMÁCIA DO REGIME NORMAL - perfumaria tributada, valor baixo, e o centavo do arredondamento.
        ///
        /// Um hidratante de R$ 25,00 sem ICMS, PIS e COFINS destacados (para a conta ficar redonda):
        ///   IBS UF = 25,00 × 0,10% = 0,025
        ///   "Valor" do motor usa arredondamento bancário (meio vai para o par): 0,02
        ///   Pelo arredondamento comum seria 0,03.
        ///
        /// O motor não muda o que já devolvia, mas entrega o valor cheio (0,025) para a aplicação decidir.
        /// </summary>
        [Fact]
        public void FarmaciaRegimeNormal_CentavoDoArredondamento()
        {
            var hidratante = new ProdutoIbsCbs
            {
                ValorProduto = 25.00m,
                QuantidadeProduto = 1m,
                PercentualIbsUF = 0.10m,
                ValorIcmsInformado = 0m,
                ValorPisInformado = 0m,
                ValorCofinsInformado = 0m
            };

            var ibs = new FacadeCalculadoraTributacao(hidratante).CalculaIbs();

            Assert.Equal(0.02m, ibs.Valor);
            Assert.Equal(0.025m, ibs.ValorSemArredondamento);
            Assert.Equal(0.03m, Arredonda(ibs.ValorSemArredondamento));
        }

        /// <summary>
        /// FARMÁCIA DO REGIME NORMAL - bonificação (brinde com 100% de desconto).
        ///
        /// Amostra de R$ 30,00 com desconto de R$ 30,00, e a nota ainda destaca R$ 2,00 de ICMS.
        ///   Conta: 30,00 − 30,00 − 2,00 = −2,00. Não existe IBS/CBS negativo: a base sai 0,00.
        /// </summary>
        [Fact]
        public void FarmaciaRegimeNormal_BonificacaoNaoGeraTributoNegativo()
        {
            var amostra = new ProdutoIbsCbs
            {
                ValorProduto = 30.00m,
                QuantidadeProduto = 1m,
                Desconto = 30.00m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 2.00m,
                ValorPisInformado = 0m,
                ValorCofinsInformado = 0m
            };

            var facade = new FacadeCalculadoraTributacao(amostra, TipoDesconto.Incondicional);
            Assert.Equal(0.00m, facade.CalculaCbs().BaseCalculo);
            Assert.Equal(0.00m, facade.CalculaIbs().Valor);
            Assert.Equal(0.00m, facade.CalculaCbs().Valor);
        }

        #endregion

        #region Valor líquido: mando o valor do produto e recebo o preço sem tributos

        /// <summary>
        /// PRODUTO DE R$ 100,00 NO REGIME NORMAL - qual é o valor líquido (preço sem tributos)?
        ///
        /// A aplicação manda só o produto e os percentuais; o motor recalcula os tributos embutidos:
        ///   ICMS 18% = 18,00; PIS 1,65% = 1,65; COFINS 7,60% = 7,60 -> tributos 27,25
        ///   vProdLiq  = 100,00 − 27,25 = 72,75
        ///   vUnComLiq = 72,75 ÷ 1 = 72,75
        /// </summary>
        [Fact]
        public void ValorLiquido_ProdutoDeCemReais_RegimeNormal()
        {
            var produto = new Produto
            {
                ValorProduto = 100.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m
            };

            var liquido = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido();

            Assert.Equal(27.25m, liquido.ValorTributosDeduzidos);
            Assert.Equal(72.75m, liquido.ValorProdutoLiquido);
            Assert.Equal(72.75m, liquido.ValorUnitarioLiquido);
            Assert.True(liquido.ConfereComValorUnitario);
        }

        /// <summary>
        /// O MESMO PRODUTO DE R$ 100,00, MAS 4 UNIDADES DE R$ 25,00, COM OS TRIBUTOS DA NOTA INFORMADOS.
        ///
        ///   A nota destaca ICMS 12,00 (base reduzida), PIS 1,65 e COFINS 7,60 -> tributos 21,25
        ///   vProdLiq  = 100,00 − 21,25 = 78,75
        ///   vUnComLiq = 78,75 ÷ 4 = 19,6875
        /// </summary>
        [Fact]
        public void ValorLiquido_ProdutoDeCemReais_TributosInformados()
        {
            var produto = new ProdutoIbsCbs
            {
                ValorProduto = 25.00m,
                QuantidadeProduto = 4m,
                ValorIcmsInformado = 12.00m,
                ValorPisInformado = 1.65m,
                ValorCofinsInformado = 7.60m
            };

            var liquido = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido();

            Assert.Equal(78.75m, liquido.ValorProdutoLiquido);
            Assert.Equal(19.6875m, liquido.ValorUnitarioLiquido);
            Assert.True(liquido.ConfereComValorUnitario);
        }

        /// <summary>
        /// PRODUTO DE R$ 100,00 NO SIMPLES NACIONAL (CSOSN 102).
        ///
        /// A nota do Simples não destaca ICMS, PIS nem COFINS: a aplicação informa os três como zero
        /// e o valor líquido é o próprio valor do produto, 100,00.
        /// (Sem informar, o motor recalcularia pelos percentuais do cadastro e tiraria tributos que a nota não tem.)
        /// </summary>
        [Fact]
        public void ValorLiquido_ProdutoDeCemReais_SimplesNacional()
        {
            var produto = new ProdutoIbsCbs
            {
                Csosn = MotorTributarioNet.Flags.Csosn.Csosn102,
                ValorProduto = 100.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,   // cadastro: ignorado porque o valor foi informado
                ValorIcmsInformado = 0m,
                ValorPisInformado = 0m,
                ValorCofinsInformado = 0m
            };

            var liquido = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido();

            Assert.Equal(100.00m, liquido.ValorProdutoLiquido);
            Assert.Equal(100.00m, liquido.ValorUnitarioLiquido);
        }

        #endregion

        #region Desconto e acréscimo

        /// <summary>
        /// FARMÁCIA DO SIMPLES NACIONAL - o mesmo produto vendido sem ajuste, com desconto e com acréscimo.
        ///
        /// No Simples a base é o valor da operação, então desconto e acréscimo mexem direto nela.
        /// O acréscimo vai em "outras despesas" (vOutro). Alíquotas: pIBSSN 0,0144 e pCBSSN 1,2954.
        ///
        ///   Venda                              Operação   vCBSSN            vIBSSN
        ///   vitamina 100,00                      100,00   1,2954  -> 1,30   0,0144  -> 0,01
        ///   com desconto de 10,00                 90,00   1,16586 -> 1,17   0,01296 -> 0,01
        ///   com acréscimo de 5,00 (cartão)       105,00   1,36017 -> 1,36   0,01512 -> 0,02
        ///   desconto 10,00 e acréscimo 5,00       95,00   1,23063 -> 1,23   0,01368 -> 0,01
        /// </summary>
        [Theory]
        [InlineData(0, 0, 100.00, 1.2954, 0.0144)]
        [InlineData(10, 0, 90.00, 1.16586, 0.01296)]
        [InlineData(0, 5, 105.00, 1.36017, 0.01512)]
        [InlineData(10, 5, 95.00, 1.23063, 0.01368)]
        public void FarmaciaDoSimples_DescontoEAcrescimoMudamOValorDaOperacao(double desconto, double acrescimo,
            double operacaoEsperada, double cbsEsperada, double ibsEsperado)
        {
            var vitamina = new Produto
            {
                ValorProduto = 100.00m,
                QuantidadeProduto = 1m,
                Desconto = (decimal)desconto,
                OutrasDespesas = (decimal)acrescimo
            };

            var resultado = new FacadeCalculadoraTributacao(vitamina, TipoDesconto.Incondicional)
                .CalculaIbsCbsSimplesNacional(percentualIbs: 0.0144m, percentualCbs: 1.2954m);

            Assert.Equal((decimal)operacaoEsperada, resultado.ValorOperacao);
            Assert.Equal((decimal)cbsEsperada, resultado.ValorCbs);
            Assert.Equal((decimal)ibsEsperado, resultado.ValorIbs);
        }

        /// <summary>
        /// FARMÁCIA DO SIMPLES NACIONAL - desconto condicional (ex.: "10,00 de desconto se pagar até o dia 5").
        ///
        /// O desconto condicional não reduz o valor da operação: a venda de 100,00 continua tributada sobre 100,00.
        /// Quem define o tipo é o TipoDesconto passado para a fachada.
        /// </summary>
        [Fact]
        public void FarmaciaDoSimples_DescontoCondicionalNaoReduzOValorDaOperacao()
        {
            var vitamina = new Produto { ValorProduto = 100.00m, QuantidadeProduto = 1m, Desconto = 10.00m };

            var incondicional = new FacadeCalculadoraTributacao(vitamina, TipoDesconto.Incondicional).CalculaIbsCbsSimplesNacional(0.0144m, 1.2954m);
            var condicional = new FacadeCalculadoraTributacao(vitamina, TipoDesconto.Condincional).CalculaIbsCbsSimplesNacional(0.0144m, 1.2954m);

            Assert.Equal(90.00m, incondicional.ValorOperacao);
            Assert.Equal(100.00m, condicional.ValorOperacao);
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - desconto e acréscimo mudam a base DUAS vezes.
        ///
        /// No regime normal o desconto e o acréscimo entram na fórmula (− vDesc, + vOutro) e também mudam
        /// o ICMS, o PIS e a COFINS que são tirados da base, porque esses tributos incidem sobre a operação.
        /// Aqui o motor recalcula os três pelos percentuais (ICMS 18%, PIS 1,65%, COFINS 7,60% = 27,25%).
        ///
        ///   Venda de tinta 1.000,00           Operação   ICMS     PIS     COFINS   Base     CBS 0,90%
        ///   sem ajuste                        1.000,00   180,00   16,50   76,00    727,50   6,55
        ///   desconto de 100,00                  900,00   162,00   14,85   68,40    654,75   5,89
        ///   acréscimo de 100,00               1.100,00   198,00   18,15   83,60    800,25   7,20
        ///   desconto 100,00 e acréscimo 100,00 1.000,00  180,00   16,50   76,00    727,50   6,55
        ///
        /// Ou seja: 100,00 de desconto tiram 72,75 da base (100,00 menos os 27,25% de tributos embutidos).
        /// </summary>
        [Theory]
        [InlineData(0, 0, 727.50, 6.55)]
        [InlineData(100, 0, 654.75, 5.89)]
        [InlineData(0, 100, 800.25, 7.20)]
        [InlineData(100, 100, 727.50, 6.55)]
        public void MaterialDeConstrucaoRegimeNormal_DescontoEAcrescimoMudamABase(double desconto, double acrescimo,
            double baseEsperada, double cbsEsperada)
        {
            var tinta = new Produto
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                Desconto = (decimal)desconto,
                OutrasDespesas = (decimal)acrescimo,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m,
                PercentualCbs = 0.90m
            };

            var cbs = new FacadeCalculadoraTributacao(tinta, TipoDesconto.Incondicional).CalculaCbs();

            Assert.Equal((decimal)baseEsperada, cbs.BaseCalculo);
            Assert.Equal((decimal)cbsEsperada, cbs.Valor);
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - desconto com os tributos INFORMADOS pela aplicação.
        ///
        /// Quando a aplicação informa ICMS, PIS e COFINS, o motor só aplica a fórmula: quem precisa já ter
        /// calculado os tributos sobre o valor com desconto é a aplicação.
        ///
        ///   Tinta 1.000,00 com desconto de 100,00; a nota destaca ICMS 162,00, PIS 14,85 e COFINS 68,40.
        ///   Base: 1.000,00 − 100,00 − 162,00 − 14,85 − 68,40 = 654,75   (igual ao recálculo do motor)
        ///
        /// Se a aplicação informar os tributos da venda cheia (180,00 / 16,50 / 76,00) junto com o desconto,
        /// a base sai 627,50: o desconto foi abatido, mas os tributos não acompanharam. O motor não corrige isso.
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoRegimeNormal_DescontoComTributosInformados()
        {
            var tinta = new ProdutoIbsCbs
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                Desconto = 100.00m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 162.00m,
                ValorPisInformado = 14.85m,
                ValorCofinsInformado = 68.40m
            };

            var facade = new FacadeCalculadoraTributacao(tinta, TipoDesconto.Incondicional);
            Assert.Equal(654.75m, facade.CalculaCbs().BaseCalculo);

            // Tributos da venda cheia informados junto com o desconto: a base fica menor do que deveria
            tinta.ValorIcmsInformado = 180.00m;
            tinta.ValorPisInformado = 16.50m;
            tinta.ValorCofinsInformado = 76.00m;
            Assert.Equal(627.50m, facade.CalculaCbs().BaseCalculo);
        }

        /// <summary>
        /// MATERIAL DE CONSTRUÇÃO DO REGIME NORMAL - desconto condicional.
        ///
        /// Na base do IBS/CBS o desconto é sempre abatido (− vDesc), seja qual for o TipoDesconto.
        /// O tipo só muda os tributos que o motor recalcula: no ICMS, PIS e COFINS do motor o desconto
        /// condicional é SOMADO à base desses tributos.
        ///
        ///   Tinta 1.000,00 com desconto de 100,00:
        ///   incondicional: tributos sobre   900,00 (245,25) -> base 1.000 − 100 − 245,25 = 654,75
        ///   condicional:   tributos sobre 1.100,00 (299,75) -> base 1.000 − 100 − 299,75 = 600,25
        ///
        /// Com os tributos informados pela aplicação, o TipoDesconto não muda nada na base do IBS/CBS.
        /// </summary>
        [Fact]
        public void MaterialDeConstrucaoRegimeNormal_DescontoCondicional()
        {
            var tinta = new Produto
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                Desconto = 100.00m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m,
                PercentualCbs = 0.90m
            };

            Assert.Equal(654.75m, new FacadeCalculadoraTributacao(tinta, TipoDesconto.Incondicional).CalculaCbs().BaseCalculo);
            Assert.Equal(600.25m, new FacadeCalculadoraTributacao(tinta, TipoDesconto.Condincional).CalculaCbs().BaseCalculo);

            var tintaInformada = new ProdutoIbsCbs
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                Desconto = 100.00m,
                PercentualCbs = 0.90m,
                ValorIcmsInformado = 162.00m,
                ValorPisInformado = 14.85m,
                ValorCofinsInformado = 68.40m
            };

            Assert.Equal(654.75m, new FacadeCalculadoraTributacao(tintaInformada, TipoDesconto.Incondicional).CalculaCbs().BaseCalculo);
            Assert.Equal(654.75m, new FacadeCalculadoraTributacao(tintaInformada, TipoDesconto.Condincional).CalculaCbs().BaseCalculo);
        }

        #endregion
    }
}
