namespace WebApiExemplosPOOESW.Model
{
    public class Cliente
    {
        private int id;
        private string nome;
        private string cpf;
        private string email;
        private string telefone;
        private string endereco;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Cpf { get => cpf; set => cpf = value; }
        public string Email { get => email; set => email = value; }
        public string Telefone { get => telefone; set => telefone = value; }
        public string Endereco { get => endereco; set => endereco = value; }

        public void Adicionar()
        {
            //Adiciona cliente
        }
        public string Excluir(int id)
        {
            //Exclui cliente
            return "Cliente excluído com sucesso";
        }
        public string Alterar(int id)
        {
            //Altera cliente
            return "Cliente alterado com sucesso";
        }
        public string PesquisarPorId(int id)
        {
            //Pesquisa cliente por ID
            return "Dados do cliente";
        }
        public void ListaTodos()
        {
            //Lista de todos os clientes
        }
        public string PesquisarPorNome(string nome)
        {
            //Pesquisa cliente por nome
            return "Dados do cliente";
        }
    }
}