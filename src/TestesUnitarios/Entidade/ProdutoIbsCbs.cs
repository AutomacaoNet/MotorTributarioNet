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

using MotorTributarioNet.Impostos;

namespace TestCalculosTributarios.Entidade
{
    /// <summary>
    /// Produto de teste que informa os valores destacados na nota para a base do IBS/CBS
    /// </summary>
    public class ProdutoIbsCbs : Produto, ITributavelIbsCbs
    {
        public decimal? ValorIcmsInformado { get; set; }
        public decimal? ValorPisInformado { get; set; }
        public decimal? ValorCofinsInformado { get; set; }
        public decimal? ValorIssqnInformado { get; set; }
        public decimal? ValorFcpInformado { get; set; }
        public decimal? ValorIcmsUfDestinoInformado { get; set; }
        public decimal? ValorFcpUfDestinoInformado { get; set; }
        public decimal? ValorImpostoImportacaoInformado { get; set; }
        public decimal? ValorIcmsMonofasicoInformado { get; set; }
        public decimal? ValorImpostoSeletivoInformado { get; set; }
        public bool PisStSomaNoTotal { get; set; }
        public bool CofinsStSomaNoTotal { get; set; }
        public decimal? ValorProdutoInformado { get; set; }
    }
}
