using Microsoft.AspNetCore.Mvc;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class ExemploPolimorfismoEstaticoController : Controller
    {
        Calculadora calculadora = new Calculadora();
        [HttpGet("Soma de 2 Valores Inteiros")]
        public string Soma2Inteiros(int numero1Usuario, int numero2Usuario)
        {
            int soma = calculadora.Somar(numero1Usuario, numero2Usuario);
            return $"Exemplo Polimorfismo Estático, soma de dois números inteiros\r\n" +
                   $"Soma de {numero1Usuario} + {numero2Usuario} = {soma}";
        }
        [HttpGet("Soma de 2 Valores Reais")]
        public string Soma2Reais(double numero1Usuario, double numero2Usuario)
        {
            double soma = calculadora.Somar(numero1Usuario, numero2Usuario);
            return $"Exemplo Polimorfismo Estático, soma de dois números reais\r\n" +
                   $"Soma de {numero1Usuario} + {numero2Usuario} = {soma}";
        }
        [HttpGet("Soma de 3 Valores Inteiros")]
        public string Soma3Inteiros(int numero1Usuario, int numero2Usuario, int numero3Usuario)
        {
            int soma = calculadora.Somar(numero1Usuario, numero2Usuario, numero3Usuario);
            return $"Exemplo Polimorfismo Estático, soma de três números inteiros\r\n" +
                   $"Soma de {numero1Usuario} + {numero2Usuario} + {numero3Usuario} = {soma}";
        }
    }
}