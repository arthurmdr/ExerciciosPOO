using Microsoft.AspNetCore.Mvc;

namespace WebApiExercicioRevisaoLogica.Controllers
{
    public class FaixaEtariaController : Controller
    {
        [HttpGet("ClassificacaoFaixaEtaria")]
        public string ClassificacaoFaixaEtaria(int idadePessoa)
        {
            int idade;
            string classificacaoFaixaEtaria = "", situacaoVoto = "";

            idade = idadePessoa;
            classificacaoFaixaEtaria = ((idade >= 0 && idade <= 12)) ? "Criança" : ((idade >= 13 && idade <= 17)) ? "Adolescente" : ((idade >= 18) && (idade <= 59)) ? "Adulto" : ((idade >= 60 && idade <= 120)) ? "Idoso" : "Idade inválida";
            situacaoVoto = (idade >= 0 && idade < 16) ? "Não pode votar" : ((idade >= 16) && (idade < 18)) || ((idade >= 70 && idade <= 120)) ? "Voto opcional" : ((idade >= 18 && idade <= 69)) ? "Voto obrigatório" : "Idade inválida";

            return $"A idade dessa pessoa é: {idade} anos\r\n" +
            $"A classificação da faixa etária dessa pessoa é: {classificacaoFaixaEtaria}\r\n" +
            $"A situação do voto dessa pessoa é: {situacaoVoto}";
        }
    }
}