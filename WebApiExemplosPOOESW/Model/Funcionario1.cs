namespace WebApiExemplosPOOESW.Model
{
    public class Funcionario1
    {
        public string nome;
        public string sexo;
        public int idade;
        public double salario;

        public double CalcularDecimoTerceiro(int mesesTrabalhados)
        {
            double decimoTerceiro = salario * mesesTrabalhados / 12;
            return Math.Round(decimoTerceiro,2);
        }
        public double CalcularFerias()
        {
            double ferias = salario + salario / 3;
            return Math.Round(ferias,2);
        }
    }
}
