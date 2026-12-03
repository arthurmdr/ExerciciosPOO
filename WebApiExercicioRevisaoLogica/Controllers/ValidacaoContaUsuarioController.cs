using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class ValidacaoContaUsuario : Controller
    {
        [HttpPost("ValidacaoAcesso")]
        public string ValidacaoAcesso(int idadeUsuario,string senhaUsuario, string acessoPermitidoUsuario)
        {
            int idade;
            string senha, resultadoPermissao = "", acessoPermitido;

            idade = idadeUsuario;
            senha = senhaUsuario;
            acessoPermitido = acessoPermitidoUsuario;
            resultadoPermissao = (idade >= 18) && (acessoPermitido == "SIM") && (senha == "senha") ? "Acesso Permitido" : "Acesso Negado";

            return $"Idade: {idade}\r\n" +
            $"Senha: {senha}\r\n" +
            $"A conta está ativa? {acessoPermitido} \r\n" +
            $"{resultadoPermissao}" ;
        }
    }
}