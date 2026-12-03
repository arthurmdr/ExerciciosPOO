using Microsoft.AspNetCore.Mvc;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class ExemploPolimorfismoDinamicoController : Controller
    {
        [HttpGet("CalcularSalarioFuncionarioComum")]
        public string CalcularSalarioFuncionarioComum(string nomeFuncionario, int horasTrabalhadas)
        {
            Funcionario funcionario = new Funcionario();
            funcionario.Nome = nomeFuncionario;
            funcionario.CalcularSalario(horasTrabalhadas);
            return $"Salário do Funcionário Comum\r\n" +
                   $"Nome: {nomeFuncionario}\r\n" +
                   $"Salário: {funcionario.Salario}\r\n" +
                   $"Bonificação:{funcionario.CalcularBonificacao()}";
        }

        [HttpGet("CalcularSalarioDiretor")]
        public string CalcularSalarioDiretor(string nomeFuncionario, int horasTrabalhadas)
        {
            Diretor diretor = new Diretor();
            diretor.Nome = nomeFuncionario;
            diretor.CalcularSalario(horasTrabalhadas);
            return $"Salário do Diretor\r\n" +
                   $"Nome: {nomeFuncionario}\r\n" +
                   $"Salário: {diretor.Salario}\r\n" +
                   $"Bonificação: R${diretor.CalcularBonificacao()}\r\n";
        }

        [HttpGet("CalcularSalarioEstagiario")]
        public string CalcularSalarioEstagiario(string nomeFuncionario, int horasTrabalhadas)
        {
            Estagiario estagiario = new Estagiario();
            estagiario.Nome = nomeFuncionario;
            estagiario.CalcularSalario(horasTrabalhadas);
            return $"Salário do Estagiário\r\n" +
                   $"Nome: {nomeFuncionario}\r\n" +
                   $"Salário: {estagiario.Salario}\r\n" +
                   $"Bonificação: R${estagiario.CalcularBonificacao()}";
        }
        [HttpGet("CalcularSalarioGerente")]
        public string CalcularSalarioGerente(string nomeFuncionario, int horasTrabalhadas)
        {
            Gerente gerente = new Gerente();
            gerente.Nome = nomeFuncionario;
            gerente.CalcularSalario(horasTrabalhadas);
            return $"Salário do Gerente\r\n" +
                   $"Nome: {nomeFuncionario}\r\n" +
                   $"Salário: R${gerente.Salario}\r\n" +
                   $"Bonificação: R${gerente.CalcularBonificacao()}";
        }
    }
}