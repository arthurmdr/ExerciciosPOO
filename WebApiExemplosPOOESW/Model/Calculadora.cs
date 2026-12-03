namespace WebApiExemplosPOOESW.Model
{
    public class Calculadora
    {
        public string Modelo { get; set; }
        public int TotalOperacoes { get; private set; }
        public double UltimoResultado {  get; set; }

        public int Somar(int numero1, int numero2)
        {
            TotalOperacoes++;
            UltimoResultado = numero1 + numero2;
            return numero1 + numero2;
        }
        public double Somar(double numero1, double numero2)
        {
            TotalOperacoes++;
            UltimoResultado = numero1 + numero2;
            return numero1 + numero2;
        }
        public int Somar(int numero1, int numero2, int numero3)
        {
            TotalOperacoes++;
            UltimoResultado = numero1 + numero2 + numero3;
            return numero1 + numero2 + numero3;
        }
    }
}