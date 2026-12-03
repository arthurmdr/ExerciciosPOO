using System.Security.Cryptography.X509Certificates;

namespace WebApiExemplosPOOESW.Model
{
    public class Veiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Cor { get; set; }

        public string RetornarDados()
        {
            return"Dados do Veículo:\r\n" +
                  $"Marca do Veículo: {Marca}\r\n" +
                  $"Modelo do Veículo: {Modelo}\r\n" +
                  $"Ano do Veículo: {Ano}\r\n" +
                  $"Cor do Veículo: {Cor}";
        }
        public string Ligar(bool ligar)
        {
            if(ligar == false)
            {
                ligar = true;
                return "O carro foi ligado";
            }
            else
            {
                return "O carro já está ligado";
            }
        }
    }
}