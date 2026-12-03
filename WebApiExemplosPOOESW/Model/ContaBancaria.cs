namespace WebApiExemplosPOOESW.Model
{
    public class ContaBancaria
    {
        private int numero;
        private string titular;
        private double saldo  = 1000;

        public int Numero { get => numero; set => numero = value; }
        public string Titular { get => titular; set => titular = value; }
        public double Saldo { get => saldo; private set => saldo = value; }

        public string RetornarDadosConta()
        {
            return $"Dados da Conta Bancária\r\n" +
                   $"Número da Conta: {numero}\r\n" +
                   $"Titular da Conta: {titular}\r\n" +
                   $"Saldo da Conta: {saldo}";
        }
        public void Depositar(double valorDeposito)
        {
            saldo = saldo + valorDeposito;
        }
        public void Sacar(double valorSaque)
        {
            saldo = saldo - valorSaque;
        }
    }
}
