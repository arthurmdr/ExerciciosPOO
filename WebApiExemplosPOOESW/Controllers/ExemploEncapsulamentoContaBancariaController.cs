using Microsoft.AspNetCore.Mvc;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class ExemploEncapsulamentoContaBancariaController : Controller
    {
        [HttpGet("RetornarDadosConta")]
        public string RetornarDadosConta(int numeroConta, 
                                         string nomeTitular)
        {
            ContaBancaria contabancaria = new ContaBancaria();
            contabancaria.Numero = numeroConta;
            contabancaria.Titular = nomeTitular;
            //contabancaria.saldo = saldoConta;
            return contabancaria.RetornarDadosConta();
        }
        [HttpPost("Depositar")]
        public string Depositar(int numeroConta,
                                string nomeTitular,
                                double valorDeposito)
        {
            ContaBancaria contabancaria = new ContaBancaria();
            contabancaria.Numero = numeroConta;
            contabancaria.Titular = nomeTitular;
            contabancaria.Depositar(valorDeposito);
            return contabancaria.RetornarDadosConta();

        }
        [HttpPost("Sacar")]
        public string Sacar(int numeroConta,
                            string nomeTitular,
                            double valorSaque)
        {
            ContaBancaria contabancaria = new ContaBancaria();
            contabancaria.Numero = numeroConta;
            contabancaria.Titular = nomeTitular;
            if (valorSaque > contabancaria.Saldo)
            {
                return "O valor não pode ser sacado, seu saldo é insuficiente";
            }
            else {
                contabancaria.Sacar(valorSaque);
                return contabancaria.RetornarDadosConta();
            }
        }
    }
}