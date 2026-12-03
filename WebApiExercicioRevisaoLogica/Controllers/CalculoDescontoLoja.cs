using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class CalculoDescontoLoja : Controller
    {
        [HttpPost("CalcularDescontoLoja")]
        public string CalcularDescontoLoja(double valorCompraCliente, double valorDescontoCliente, int percentualDescontoCliente, string situacaoCadastroCliente)
        {
            double valorCompra, valorDesconto, percentualDesconto;
            string situacaoCadastro = "";

            valorCompra = valorCompraCliente;
            valorDesconto = valorDescontoCliente;
            percentualDesconto = percentualDescontoCliente;
            situacaoCadastro = situacaoCadastroCliente;

            percentualDesconto = (valorCompra < 500) ? 5 : (valorCompra >= 500 && valorCompra <= 1000) ? 10 : 15;
            percentualDesconto = (situacaoCadastro == "SIM") ? percentualDesconto + 5 : percentualDesconto;
            valorDesconto = percentualDesconto / 100 * valorCompra;
            valorCompra = valorCompra - valorDesconto;
            return $"Percentual de desconto: {percentualDesconto}%\r\n" +
                   $"Valor do desconto: R${valorDesconto}\r\n" +
                   $"Valor final: R${valorCompra}\r\n";
        }
    }
}
