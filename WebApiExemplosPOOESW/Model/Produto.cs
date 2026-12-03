using System.Reflection.Metadata;

namespace WebApiExemplosPOOESW.Model
{
    public class Produto
    {
        private int id;
        private string nome;
        private string descricao;
        private int quantidadeEstoque;
        private string unidadeMedida;
        private double precoUnitario;
        private Blob imagemProduto;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Descricao { get => descricao; set => descricao = value; }
        public int QuantidadeEstoque { get => quantidadeEstoque; set => quantidadeEstoque = value; }
        public string UnidadeMedida { get => unidadeMedida; set => unidadeMedida = value; }
        public double PrecoUnitario { get => precoUnitario; set => precoUnitario = value; }
        public Blob ImagemProduto { get => imagemProduto; set => imagemProduto = value; }

        public void Adicionar()
        {
            //Adiciona produto
        }
        public string Excluir(int id)
        {
            //Exclui produto
            return "Produto excluído com sucesso";
        }
        public string Alterar(int id)
        {
            //Altera produto
            return "Produto alterado com sucesso";
        }
        public string PesquisarProdutoPorId(int id)
        {
            //Pesquisa produto por id
            return "Dados do produto";
        }
        public void ListarTodosProdutos()
        {
            //Lista todos os produtos
        }
    }
}