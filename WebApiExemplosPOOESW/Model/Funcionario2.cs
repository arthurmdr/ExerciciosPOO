namespace WebApiExemplosPOOESW.Model
{
    public class Funcionario2
    {
        private int id;
        private string nome;
        private string cpf;
        private string email;
        private string cargo;
        private double salario;
        private DateTime dataAdmissao;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Cpf { get => cpf; set => cpf = value; }
        public string Email { get => email; set => email = value; }
        public string Cargo { get => cargo; set => cargo = value; }
        public double Salario { get => salario; set => salario = value; }
        public DateTime DataAdmissao { get => dataAdmissao; set => dataAdmissao = value; }

        public void Adicionar()
        {
            //Adicionar valores ao banco de dados
        }
        public void Excluir(int id)
        {
            //Exclui valores do banco de dados
        }
        public void Alterar(int id)
        {
            //Alterar os valores do banco de dados
        }
        public string PesquisarPorId(int id)
        {
            //Pesquisa ID no banco de dados
            return "Dados do Funcionário";
        }
        public string PesquisarPorNome(string nome)
        {
            //Adicionar valores ao banco de dados
            return "Dados do Funcionário";
        }
        public void ListaTodos()
        {
            //Mostra uma lista de todos os valores do banco de dados
        }
    }
}