using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class Funcionario1Controller : Controller
    {
        [HttpGet("RetornarDadosFuncionario")]
        public string RetornarDadosFuncionario(string nomeFuncionario,
                                               string sexoFuncionario,
                                               int idadeFuncionario,
                                               double salarioFuncionario)
        {
            Funcionario1 funcionario = new Funcionario1();
            funcionario.nome = nomeFuncionario;
            funcionario.sexo = sexoFuncionario;
            funcionario.idade = idadeFuncionario;
            funcionario.salario = salarioFuncionario;

            return $"Dados Funcionário\r\n" +
                   $"Nome Funcionário: {funcionario.nome}\r\n" +
                   $"Sexo do Funcionário: {funcionario.sexo}\r\n" +
                   $"Idade do Funcionário: {funcionario.idade}\r\n" +
                   $"Salário: R${funcionario.salario}";
        }
        [HttpPost("CalcularDecimoTerceiro")]
        public string CalcularDecimoTerceiro(string nomeFuncionario,
                                               string sexoFuncionario,
                                               int idadeFuncionario,
                                               double salarioFuncionario,
                                               int meses)
        {


            Funcionario1 funcionario = new Funcionario1();
            funcionario.nome = nomeFuncionario;
            funcionario.sexo = sexoFuncionario;
            funcionario.idade = idadeFuncionario;
            funcionario.salario = salarioFuncionario;
            double decimoTerceiro = funcionario.CalcularDecimoTerceiro(meses);
            return $"Dados Funcionário\r\n" +
                   $"Nome Funcionário: {funcionario.nome}\r\n" +
                   $"Sexo do Funcionário: {funcionario.sexo}\r\n" +
                   $"Idade do Funcionário: {funcionario.idade}\r\n" +
                   $"Salário: R${funcionario.salario}\r\n" +
                   $"Décimo Terceiro: R${decimoTerceiro}";
        }
        [HttpGet("CalcularFerias")]

        public string CalcularSalarioFerias(string nomeFuncionario,
                                     string sexoFuncionario,
                                     int idadeFuncionario,
                                     double salarioFuncionario)
                                     
        {
            Funcionario1 funcionario = new Funcionario1();
            funcionario.nome = nomeFuncionario;
            funcionario.sexo = sexoFuncionario;
            funcionario.idade = idadeFuncionario;
            funcionario.salario = salarioFuncionario;
            double salarioFerias = funcionario.CalcularFerias();
            return $"Dados Funcionário\r\n" +
                   $"Nome Funcionário: {funcionario.nome}\r\n" +
                   $"Sexo do Funcionário: {funcionario.sexo}\r\n" +
                   $"Idade do Funcionário: {funcionario.idade}\r\n" +
                   $"Salário: R${funcionario.salario}\r\n" +
                   $"Salário das Férias: R${salarioFerias}";
        }
    }
}  