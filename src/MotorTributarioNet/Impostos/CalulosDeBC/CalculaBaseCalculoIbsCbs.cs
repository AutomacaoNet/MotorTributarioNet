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

using MotorTributarioNet.Flags;
using MotorTributarioNet.Impostos.CalulosDeBC.Base;
using MotorTributarioNet.Impostos.Tributacoes;

namespace MotorTributarioNet.Impostos.CalulosDeBC
{
    /// <summary>
    /// Calcula a base de cálculo do IBS (Imposto sobre Bens e Serviços) e CBS (Contribuição sobre Bens e Serviços)
    /// Reforma Tributária - LC 214/2025 - Nota Técnica 2025.002
    /// Fórmula (NT 2025.002, página 19, regra UB16-10):
    /// vProd + vServ + vFrete + vSeg + vOutro + vII - vDesc - vPis - vCofins - vIcms - vIcmsUfDest - vFcp - vFcpUfDest - vIcmsMono - vIssqn + vIS
    /// </summary>
    public class CalculaBaseCalculoIbsCbs : CalculaBaseCalculoBase
    {
        private readonly ITributavel _tributavel;
        private readonly TipoDesconto _tipoDesconto;
        private readonly ITributavelIbsCbs _valoresInformados;

        public CalculaBaseCalculoIbsCbs(ITributavel tributavel, TipoDesconto tipoDesconto) : base(tributavel)
        {
            _tributavel = tributavel;
            _tipoDesconto = tipoDesconto;
            // Interface opcional: quando o tributável não a implementa, tudo é recalculado como antes
            _valoresInformados = tributavel as ITributavelIbsCbs;
        }

        /// <summary>
        /// Calcula a base de cálculo conforme a fórmula da NT 2025.002
        /// A base nunca é negativa: resultado menor que zero é devolvido como zero
        /// </summary>
        public decimal CalculaBaseCalculo()
        {
            // vProd + vServ + vFrete + vSeg + vOutro
            var baseCalculo = CalculaValorProdutoMaisAcessorias();

            // + vII (Imposto de Importação) - somente quando informado
            baseCalculo += ObterValorImpostoImportacao();

            // - vDesc (Desconto)
            baseCalculo -= _tributavel.Desconto;

            // - vPis (Valor do PIS)
            baseCalculo -= CalcularValorPis();

            // - vCofins (Valor da COFINS)
            baseCalculo -= CalcularValorCofins();

            // - vIcms (Valor do ICMS)
            baseCalculo -= CalcularValorIcms();

            // - vIcmsUfDest (ICMS UF Destino) - somente quando informado
            baseCalculo -= ObterValorIcmsUfDest();

            // - vFcp (Valor do FCP)
            baseCalculo -= ObterValorFcp();

            // - vFcpUfDest (FCP UF Destino) - somente quando informado
            baseCalculo -= ObterValorFcpUfDest();

            // - vIcmsMono (ICMS Monofásico) - somente quando informado
            baseCalculo -= ObterValorIcmsMonofasico();

            // - vIssqn (Valor do ISSQN)
            baseCalculo -= CalcularValorIssqn();

            // + vIS (Imposto Seletivo) - somente quando informado
            baseCalculo += ObterValorImpostoSeletivo();

            // Não existe IBS/CBS negativo: desconto e tributos acima do valor do item zeram a base
            if (baseCalculo < 0m)
                return 0m;

            return baseCalculo;
        }

        /// <summary>
        /// Valor total do item (vProd): o informado via <see cref="ITributavelIbsCbs"/> (valor da nota)
        /// ou, na falta dele, valor unitário × quantidade com todas as casas
        /// </summary>
        public decimal ObterValorProduto()
        {
            return _valoresInformados?.ValorProdutoInformado ?? _tributavel.ValorProduto * _tributavel.QuantidadeProduto;
        }

        /// <summary>
        /// vProd + vFrete + vSeg + vOutro
        /// </summary>
        private decimal CalculaValorProdutoMaisAcessorias()
        {
            return ObterValorProduto() + _tributavel.Frete + _tributavel.Seguro + _tributavel.OutrasDespesas;
        }

        /// <summary>
        /// Calcula o valor do PIS para dedução da base
        /// </summary>
        public decimal CalcularValorPis()
        {
            // ST cobrada por fora (soma no total da nota): o valor nunca esteve na base, então não é deduzido
            if (_valoresInformados != null && _valoresInformados.PisStSomaNoTotal)
                return 0m;

            // Valor informado (inclusive zero) prevalece sobre o recálculo; nulo recalcula
            if (_valoresInformados?.ValorPisInformado != null)
                return _valoresInformados.ValorPisInformado.Value;

            var tributacaoPis = new TributacaoPis(_tributavel, _tipoDesconto);
            return tributacaoPis.Calcula().Valor;
        }

        /// <summary>
        /// Calcula o valor da COFINS para dedução da base
        /// </summary>
        public decimal CalcularValorCofins()
        {
            // ST cobrada por fora (soma no total da nota): o valor nunca esteve na base, então não é deduzido
            if (_valoresInformados != null && _valoresInformados.CofinsStSomaNoTotal)
                return 0m;

            // Valor informado (inclusive zero) prevalece sobre o recálculo; nulo recalcula
            if (_valoresInformados?.ValorCofinsInformado != null)
                return _valoresInformados.ValorCofinsInformado.Value;

            var tributacaoCofins = new TributacaoCofins(_tributavel, _tipoDesconto);
            return tributacaoCofins.Calcula().Valor;
        }

        /// <summary>
        /// Calcula o valor do ICMS para dedução da base
        /// </summary>
        public decimal CalcularValorIcms()
        {
            // Valor informado (inclusive zero) prevalece sobre o recálculo; nulo recalcula
            if (_valoresInformados?.ValorIcmsInformado != null)
                return _valoresInformados.ValorIcmsInformado.Value;

            var tributacaoIcms = new TributacaoIcms(_tributavel, _tipoDesconto);
            return tributacaoIcms.Calcula().Valor;
        }

        /// <summary>
        /// Calcula o valor do ISSQN para dedução da base
        /// </summary>
        public decimal CalcularValorIssqn()
        {
            // Valor informado (inclusive zero) prevalece sobre o recálculo; nulo recalcula
            if (_valoresInformados?.ValorIssqnInformado != null)
                return _valoresInformados.ValorIssqnInformado.Value;

            if (_tributavel.IsServico && _tributavel.PercentualIssqn > 0)
            {
                var tributacaoIssqn = new TributacaoIssqn(_tributavel, _tipoDesconto);
                return tributacaoIssqn.Calcula(false).Valor;
            }
            return 0m;
        }

        /// <summary>
        /// Obtém o valor do Imposto de Importação (vII), quando informado via <see cref="ITributavelIbsCbs"/>
        /// </summary>
        private decimal ObterValorImpostoImportacao()
        {
            // Sem valor informado nada é somado
            return _valoresInformados?.ValorImpostoImportacaoInformado ?? 0m;
        }

        /// <summary>
        /// Obtém o valor do ICMS UF Destino (vIcmsUfDest), quando informado via <see cref="ITributavelIbsCbs"/>
        /// </summary>
        private decimal ObterValorIcmsUfDest()
        {
            // Sem valor informado não há dedução
            return _valoresInformados?.ValorIcmsUfDestinoInformado ?? 0m;
        }

        /// <summary>
        /// Obtém o valor do FCP (Fundo de Combate à Pobreza): o informado via
        /// <see cref="ITributavelIbsCbs"/> ou, na falta dele, uma estimativa pelo percentual
        /// </summary>
        private decimal ObterValorFcp()
        {
            // Valor informado (inclusive zero) prevalece sobre a estimativa; nulo estima
            if (_valoresInformados?.ValorFcpInformado != null)
                return _valoresInformados.ValorFcpInformado.Value;

            // Cálculo simplificado - pode ser melhorado posteriormente
            if (_tributavel.PercentualFcp > 0)
            {
                var baseCalculoFcp = CalculaValorProdutoMaisAcessorias() - _tributavel.Desconto;
                return baseCalculoFcp * _tributavel.PercentualFcp / 100;
            }
            return 0m;
        }

        /// <summary>
        /// Obtém o valor do FCP UF Destino (vFcpUfDest), quando informado via <see cref="ITributavelIbsCbs"/>
        /// </summary>
        private decimal ObterValorFcpUfDest()
        {
            // Sem valor informado não há dedução
            return _valoresInformados?.ValorFcpUfDestinoInformado ?? 0m;
        }

        /// <summary>
        /// Obtém o valor do ICMS Monofásico (vIcmsMono), quando informado via <see cref="ITributavelIbsCbs"/>
        /// </summary>
        private decimal ObterValorIcmsMonofasico()
        {
            // Sem valor informado não há dedução
            return _valoresInformados?.ValorIcmsMonofasicoInformado ?? 0m;
        }

        /// <summary>
        /// Obtém o valor do Imposto Seletivo (vIS), quando informado via <see cref="ITributavelIbsCbs"/>
        /// O IS é um novo imposto da reforma tributária que incidirá sobre produtos específicos;
        /// o motor não o calcula, apenas aceita o valor já apurado
        /// </summary>
        private decimal ObterValorImpostoSeletivo()
        {
            // Sem valor informado nada é somado
            return _valoresInformados?.ValorImpostoSeletivoInformado ?? 0m;
        }
    }
}
