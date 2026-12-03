namespace WebApiExemplosPOOESW.Model
{
    public class Pessoa
    {
        //Usando autopropriedades do c# para criar os métodos getters e setters
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }

        public string RetornaDadosPessoa()
        {
            return $"Dados da Pessoa\r\n" +
                   $"Nome da Pessoa: {Nome}\r\n" +
                   $"Endereço da Pessoa: {Endereco}\r\n" +
                   $"Telefone da Pessoa: {Telefone}\r\n" +
                   $"Email da Pessoa:{Email}";
        }
    }
}
