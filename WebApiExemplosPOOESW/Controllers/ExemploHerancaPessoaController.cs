using Microsoft.AspNetCore.Mvc;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class ExemploHerancaPessoaController : Controller
    {
        [HttpGet("RetornarDadosPessoa")]
        public string RetornarDadosPessoa(string nomePessoa,
                                          string telefonePessoa,
                                          string enderecoPessoa,
                                          string emailPessoa)
        {
            Pessoa pessoa = new Pessoa();
            pessoa.Nome = nomePessoa;
            pessoa.Telefone = telefonePessoa;
            pessoa.Endereco = enderecoPessoa;
            pessoa.Email = emailPessoa;
            return pessoa.RetornaDadosPessoa();
        }
        [HttpGet("RetornaDadosPessoaFísica")]
        public string RetornarDadosPessoaFisica(string nomePessoa,
                                                string telefonePessoa,
                                                string enderecoPessoa,
                                                string emailPessoa,
                                                string cpfPessoa,
                                                DateTime dataNascimentoPessoa,
                                                string sexoPessoa)
        {
            PessoaFisica pessoaFisica = new PessoaFisica();
            pessoaFisica.Nome = nomePessoa;
            pessoaFisica.Endereco = enderecoPessoa;
            pessoaFisica.Telefone = telefonePessoa;
            pessoaFisica.Email = emailPessoa;
            pessoaFisica.Cpf = cpfPessoa;
            pessoaFisica.DataNascimento = dataNascimentoPessoa;
            pessoaFisica.Sexo = sexoPessoa;
            return pessoaFisica.RetornaDadosPessoa();
        }
        [HttpGet("RetornaDadosPessoaJurídica")]
        public string RetornarDadosPessoaJuridica(string nomePessoa,
                                                  string telefonePessoa,
                                                  string enderecoPessoa,
                                                  string emailPessoa,
                                                  string cnpjPessoa,
                                                  string razaoSocialPessoa,
                                                  string nomeFantasiaPessoa)
        {
            PessoaJuridica pessoaJuridica = new PessoaJuridica();
            pessoaJuridica.Nome = nomePessoa;
            pessoaJuridica.Endereco = enderecoPessoa;
            pessoaJuridica.Telefone = telefonePessoa;
            pessoaJuridica.Email = emailPessoa;
            pessoaJuridica.Cnpj = cnpjPessoa;
            pessoaJuridica.RazaoSocial = razaoSocialPessoa;
            pessoaJuridica.NomeFantasia = nomeFantasiaPessoa;
            return pessoaJuridica.RetornaDadosPessoa();
        }
    }
}