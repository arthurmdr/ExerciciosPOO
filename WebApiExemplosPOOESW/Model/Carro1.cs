using System.Reflection;

namespace WebApiExemplosPOOESW.Model
{
    public class Carro1
    {
        public string marca;
        public string modelo;
        public string placa;
        public string cor;
        public int numeroMarchas;
        public int anoFabricacao;
        public int anoModelo;
        public double velocidade;
        public bool ligado;
        public bool desligado;

        public string Buzinar()
        {
            return "BIIIIIIIIIIII!";
        }
        public double Acelerar(double velocidadeAceleracao)
        {
            velocidade = velocidade + velocidadeAceleracao;
            return velocidade;

        }
        public string Ligar()
        {
            if (ligado == false)
            {
                ligado = true;
                return "O carro foi ligado";
            }
            else
            {
                return "O carro já está ligado";
            }
        }
        public string Desligar()
        {
            if (desligado == false)
            {
                desligado = true;
                return "O carro foi desligado";
            }
            else
            {
                return "O carro já está desligado";
            }
        }
    }
}
