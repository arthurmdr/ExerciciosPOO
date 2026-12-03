namespace WebApiExemplosPOOESW.Model
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; protected set; }

        public virtual double CalcularSalario(int horasTrabalhadas)
        {
            Salario = horasTrabalhadas * 100;
            return Salario;
        }
        public virtual double CalcularBonificacao()
        {
            double Bonificacao = Salario * 0.10;
            return Bonificacao;
        }
    }
}
