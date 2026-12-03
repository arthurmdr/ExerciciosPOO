using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class LeituraExibicaoVetor : Controller
    {
        [HttpPost("LeituraExibicaoVetor")]
        public string LerExibirVetor(int[] numerosVetor = new int[10])
        {
            int[] numeros = new int[10];
            numeros = numerosVetor;
            
            return View();
        }
    }
}
