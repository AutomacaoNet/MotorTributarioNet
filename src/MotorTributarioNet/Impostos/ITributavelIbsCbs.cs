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
    /// Interface opcional para informar ao motor os valores de tributos já destacados na nota,
    /// usados na dedução da base de cálculo do IBS/CBS (Reforma Tributária - LC 214/2025).
    /// O tributável que também implementar esta interface tem os valores informados usados no
    /// lugar do recálculo feito a partir dos percentuais.
    /// Cada valor é independente: nulo significa "não informado" (o motor recalcula como antes);
    /// zero significa que a nota não destaca o tributo (nada é deduzido da base).
    /// </summary>
    public interface ITributavelIbsCbs
    {
        /// <summary>
        /// Valor do ICMS destacado na nota (vICMS). Nulo para o motor recalcular.
        /// </summary>
        decimal? ValorIcmsInformado { get; }

        /// <summary>
        /// Valor do PIS destacado na nota (vPIS). Nulo para o motor recalcular.
        /// </summary>
        decimal? ValorPisInformado { get; }

        /// <summary>
        /// Valor da COFINS destacado na nota (vCOFINS). Nulo para o motor recalcular.
        /// </summary>
        decimal? ValorCofinsInformado { get; }

        /// <summary>
        /// Valor do ISSQN destacado na nota (vISSQN). Nulo para o motor recalcular.
        /// </summary>
        decimal? ValorIssqnInformado { get; }

        /// <summary>
        /// Valor do FCP destacado na nota (vFCP). Nulo para o motor estimar pelo percentual.
        /// </summary>
        decimal? ValorFcpInformado { get; }

        /// <summary>
        /// Valor do ICMS de partilha para a UF de destino (vICMSUFDest). Nulo equivale a zero.
        /// </summary>
        decimal? ValorIcmsUfDestinoInformado { get; }

        /// <summary>
        /// Valor do FCP da UF de destino (vFCPUFDest). Nulo equivale a zero.
        /// </summary>
        decimal? ValorFcpUfDestinoInformado { get; }

        /// <summary>
        /// Valor do Imposto de Importação (vII). Soma na base. Nulo equivale a zero.
        /// </summary>
        decimal? ValorImpostoImportacaoInformado { get; }

        /// <summary>
        /// Valor do ICMS monofásico (vICMSMono). Nulo equivale a zero.
        /// </summary>
        decimal? ValorIcmsMonofasicoInformado { get; }

        /// <summary>
        /// Valor do Imposto Seletivo (vIS). Soma na base. Nulo equivale a zero.
        /// </summary>
        decimal? ValorImpostoSeletivoInformado { get; }

        /// <summary>
        /// Indica que o PIS-ST é cobrado por fora, somando no total da nota (indSomaPISST = 1).
        /// Quando verdadeiro, o PIS não é deduzido da base, nem o informado nem o recalculado.
        /// </summary>
        bool PisStSomaNoTotal { get; }

        /// <summary>
        /// Indica que a COFINS-ST é cobrada por fora, somando no total da nota (indSomaCOFINSST = 1).
        /// Quando verdadeiro, a COFINS não é deduzida da base, nem a informada nem a recalculada.
        /// </summary>
        bool CofinsStSomaNoTotal { get; }

        /// <summary>
        /// Valor total do item como está na nota (vProd, com 2 casas) - é o total, não o unitário.
        /// Quando informado, substitui "valor unitário × quantidade" na base do IBS/CBS, no valor da
        /// operação do Simples Nacional e no valor líquido, para o cálculo partir exatamente do valor
        /// da nota (item fracionado pode ter preço × quantidade com mais de 2 casas).
        /// Nulo para o motor usar valor unitário × quantidade com todas as casas, como antes.
        /// </summary>
        decimal? ValorProdutoInformado { get; }
    }
}
