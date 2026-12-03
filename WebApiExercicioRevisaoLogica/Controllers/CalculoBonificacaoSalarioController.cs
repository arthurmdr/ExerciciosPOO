using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class CalculoBonificacaoSalarioController : Controller
    {
        [HttpPost("CalculoBonificacao")]
        public string CalculoBonificacao(int anosFuncionario, double salarioFuncionario)
        {
            int anos;
            double salario, percentualBonificacao, valorBonificacao;

            anos = anosFuncionario;
            salario = salarioFuncionario;

            percentualBonificacao = (salario < 2000) ? 20 : (salario >= 2000 && salario <= 5000) ? 10 : 5;
            percentualBonificacao = (anos > 10) ? percentualBonificacao + 5 : percentualBonificacao;
            valorBonificacao = (percentualBonificacao / 100) * salario;
            salario += valorBonificacao;


            return $"Percentual de bonificação do funcionário: {percentualBonificacao}%\n\r" +
            $"Valor da bonificação do funcionário:R${valorBonificacao}\n\r" +
            $"Salário final: R${salario}";
        }
    }
}
