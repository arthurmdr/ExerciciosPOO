using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class CalculoMediaSomaVetor : Controller
    {
        [HttpPost("CalculoMediaSomaVetor")]
        public string CalcularMediaSomaVetor(double[] numerosVetor = new double[10], double somaVetor, double mediaVetor, double menorValorVetor, double maiorValorVetor)
        {
            double[] numeros = new double[10];
            double soma = 0;
            double menor = double.MaxValue;
            double maior = double.MinValue;
            double media;

            numeros = numerosVetor;
            soma = somaVetor;
            media = mediaVetor;
            menor = menorValorVetor;
            maior = maiorValorVetor;



            return View();
        }
    }
}
